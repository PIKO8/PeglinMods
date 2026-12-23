"""Build individual Thunderstore packages for the Peglin workspace."""

import argparse
import json
import os
import re
import struct
import subprocess
import sys
from pathlib import Path
from tempfile import NamedTemporaryFile
from zipfile import ZIP_DEFLATED, ZipFile


PROJECTS = Path(__file__).resolve().parent
WORKSPACE = PROJECTS.parent
PACKAGING = PROJECTS / "thunderstore"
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


def package_mod(name, mod, manifest, dll, destination, manager_layout):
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
            name, mod, manifest, Path(properties[name]["TargetPath"]),
            output / f"{name}.zip", args.manager,
        )


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(f"Build failed: {error}")
