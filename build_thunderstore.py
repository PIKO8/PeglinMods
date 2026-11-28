"""Build individual Thunderstore packages for the Peglin workspace."""

import argparse
import json
import os
import re
import struct
import subprocess
import sys
from pathlib import Path
from tempfile import NamedTemporaryFile, TemporaryDirectory
from zipfile import ZIP_DEFLATED, ZipFile


PROJECTS = Path(__file__).resolve().parent
WORKSPACE = PROJECTS.parent
PACKAGING = PROJECTS / "thunderstore"
UNITY_PROJECT = WORKSPACE / "UnityAssetsProject"
UNITY_BUNDLES = UNITY_PROJECT / "Assets" / "AssetBundles"
CONFIGURATION = "Release"
PACKAGE_README = "README.thunderstore.md"


def project_properties(project):
    result = subprocess.run(
        [
            "dotnet", "msbuild", str(project), "-nologo",
            f"-p:Configuration={CONFIGURATION}",
            "-getProperty:TargetPath,Version,Description",
        ],
        stdout=subprocess.PIPE,
        encoding="utf-8",
        errors="replace",
        check=True,
    )
    return json.loads(result.stdout)["Properties"]


def build_projects(projects):
    game_path = os.environ.get("PEGLIN_PATH")
    if not game_path or not (Path(game_path) / "Peglin_Data/Managed/Assembly-CSharp.dll").is_file():
        raise ValueError("Set PEGLIN_PATH or --peglin-path to the installed Peglin game directory.")
    for project in projects:
        print(f"Building .NET: {project.name}", flush=True)
        subprocess.run(
            ["dotnet", "build", str(project), "-c", CONFIGURATION, "--nologo"],
            check=True,
        )


def unity_editor(explicit_path):
    if explicit_path is None:
        version_file = UNITY_PROJECT / "ProjectSettings" / "ProjectVersion.txt"
        version = version_file.read_text(encoding="utf-8").splitlines()[0].split(": ", 1)[1]
        program_files = Path(os.environ.get("ProgramFiles", r"C:\Program Files"))
        explicit_path = program_files / "Unity/Hub/Editor" / version / "Editor/Unity.exe"
    path = Path(explicit_path).expanduser().resolve()
    if not path.is_file():
        raise FileNotFoundError(f"Unity Editor not found at {path}. Set --unity or UNITY_PATH.")
    return path


def build_bundles(editor, output, log):
    print(f"Building Windows Unity asset bundles. Log: {log}", flush=True)
    result = subprocess.run(
        [
            str(editor), "-batchmode", "-nographics", "-quit",
            "-projectPath", str(UNITY_PROJECT), "-buildTarget", "Win64",
            "-executeMethod", "CreateAssersBundle.BuildThunderstoreBundles",
            "-logFile", str(log),
        ],
        env={**os.environ, "PEGLIN_BUNDLE_OUTPUT": str(output)},
    )
    if result.returncode:
        raise ValueError(f"Unity exited with code {result.returncode}. See {log}.")


def package_mod(name, mod, manifest, dll, bundle_dir, destination, manager_layout):
    project_dir = (PROJECTS / mod["project"]).parent
    icon = PACKAGING / "icons" / mod.get("icon", f"{name}.png")
    with icon.open("rb") as file:
        header = file.read(24)
    if (
        len(header) != 24
        or header[:8] != b"\x89PNG\r\n\x1a\n"
        or header[12:16] != b"IHDR"
        or struct.unpack(">II", header[16:24]) != (256, 256)
    ):
        raise ValueError(f"Expected a 256x256 PNG icon: {icon}")

    prefix = "plugins/" if manager_layout else ""
    assets = WORKSPACE / "Assets" / name
    payload = {prefix + dll.name: dll}
    if assets.is_dir():
        payload[prefix + "Assets/"] = assets
        for path in sorted(assets.rglob("*")):
            archive_path = prefix + "Assets/" + path.relative_to(assets).as_posix()
            payload[archive_path + ("/" if path.is_dir() else "")] = path
    for bundle in mod.get("bundles", []):
        archive_path = prefix + f"Assets/{bundle}.bundle"
        if archive_path in payload or archive_path + "/" in payload:
            raise ValueError(f"{name} has both a loose asset and a Unity bundle at {archive_path}.")
        payload[archive_path] = bundle_dir / bundle

    # Replace a previous archive only after the new ZIP has closed successfully.
    with NamedTemporaryFile(dir=destination.parent, suffix=".tmp", delete=False) as file:
        temporary_zip = Path(file.name)
    try:
        with ZipFile(temporary_zip, "w", ZIP_DEFLATED) as archive:
            archive.writestr("manifest.json", json.dumps(manifest, ensure_ascii=False, indent=2) + "\n")
            archive.write(icon, "icon.png")
            archive.write(project_dir / PACKAGE_README, "README.md")
            changelog = project_dir / "CHANGELOG.md"
            if changelog.is_file():
                archive.write(changelog, "CHANGELOG.md")
            for archive_path, path in payload.items():
                archive.write(path, archive_path)
        temporary_zip.replace(destination)
    finally:
        temporary_zip.unlink(missing_ok=True)
    print(f"Created {destination}", flush=True)


def main():
    config = json.loads((PACKAGING / "packages.json").read_text(encoding="utf-8"))
    mods = config["mods"]
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mods", nargs="*", metavar="MOD", help="Select mods (default: all). Choices: " + ", ".join(mods))
    parser.add_argument("--peglin-path", type=Path, help="Game directory (default: PEGLIN_PATH).")
    parser.add_argument("--unity", type=Path, help="Unity.exe path (default: UNITY_PATH or Unity Hub).")
    parser.add_argument("--skip-unity", action="store_true", help="Reuse the bundles from UnityAssetsProject/Assets/AssetBundles.")
    parser.add_argument("--manager", action="store_true", help="Put the DLL and Assets under plugins/ for mod manager installation.")
    args = parser.parse_args()
    selected = dict.fromkeys(args.mods or mods)
    for name in selected:
        if name not in mods:
            parser.error(f"Unknown mod {name!r}. Choices: {', '.join(mods)}")
        readme = (PROJECTS / mods[name]["project"]).with_name(PACKAGE_README)
        if not readme.is_file():
            raise FileNotFoundError(f"Missing Thunderstore README for {name}: {readme}")

    if args.peglin_path is not None:
        os.environ["PEGLIN_PATH"] = str(args.peglin_path.expanduser().resolve())

    bundles = {bundle for name in selected for bundle in mods[name].get("bundles", [])}
    build_unity = bool(bundles) and not args.skip_unity
    editor = unity_editor(args.unity or os.environ.get("UNITY_PATH")) if build_unity else None
    if build_unity and (UNITY_PROJECT / "Temp" / "UnityLockfile").exists():
        raise ValueError("Close UnityAssetsProject in Unity, or use --skip-unity to reuse existing bundles.")

    needed = dict.fromkeys(selected)
    for name in selected:
        needed.update(dict.fromkeys(mods[name].get("depends_on", [])))
    properties = {name: project_properties(PROJECTS / mods[name]["project"]) for name in needed}
    for name, values in properties.items():
        if not re.fullmatch(r"(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)", values["Version"]):
            raise ValueError(f"{name} must specify a Major.Minor.Patch version, got {values['Version']!r}.")

    projects = [PROJECTS / mods[name]["project"] for name in selected]
    build_projects([PROJECTS / "ContentLib.sln"] if set(selected) == set(mods) else projects)

    output = WORKSPACE / "dist"
    if args.manager:
        output /= "thunderstore"
    output.mkdir(parents=True, exist_ok=True)
    with TemporaryDirectory(prefix="peglin-bundles-") as temporary_dir:
        bundle_dir = Path(temporary_dir) if build_unity else UNITY_BUNDLES
        if build_unity:
            build_bundles(editor, bundle_dir, output / "unity-build.log")
        for bundle in sorted(bundles):
            path = bundle_dir / bundle
            if not path.is_file() or path.stat().st_size == 0:
                raise ValueError(f"Unity bundle missing or empty: {path}")
        for name in selected:
            mod = mods[name]
            manifest = {
                "name": name,
                "version_number": properties[name]["Version"],
                "website_url": config["website_url"],
                "description": mod.get("description", properties[name]["Description"]),
                "dependencies": config["dependencies"] + [
                    f"{config['team']}-{dependency}-{properties[dependency]['Version']}"
                    for dependency in mod.get("depends_on", [])
                ],
            }
            package_mod(
                name, mod, manifest, Path(properties[name]["TargetPath"]), bundle_dir,
                output / f"{name}.zip", args.manager,
            )


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(f"Build failed: {error}")
