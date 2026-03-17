## Setting the `PEGLIN_PATH` Environment Variable

The `PEGLIN_PATH` variable is used to specify the path to the Peglin game folder.  
Below are the methods to set it on different operating systems.

---

### Windows

#### Temporary (for the current command prompt session)
```cmd
set PEGLIN_PATH=C:\full\path\to\Peglin
```

#### Permanent (for all new sessions)
**Via Graphical Interface:**
1. Open **Control Panel** → **System** → **Advanced system settings**.
2. Click the **Environment Variables** button.
3. In the **User variables** section, click **New**.
4. In the **Variable name** field, enter: `PEGLIN_PATH`
5. In the **Variable value** field, specify the path to the Peglin folder (e.g., `C:\Games\Peglin`).
6. Click **OK** in all open windows.

**Via Command Line (as Administrator):**
```cmd
setx PEGLIN_PATH "C:\full\path\to\Peglin" /M
```
> The `/M` flag sets a system-wide variable. Without it, the variable is set only for the current user.

---

### Linux / macOS

#### Temporary (for the current terminal)
```bash
export PEGLIN_PATH=/full/path/to/Peglin
```

#### Permanent (for the current user)
Add the export line to your shell configuration file:

- **Bash** (`~/.bashrc`):
  ```bash
  echo 'export PEGLIN_PATH=/full/path/to/Peglin' >> ~/.bashrc
  source ~/.bashrc
  ```
- **Zsh** (`~/.zshrc`):
  ```bash
  echo 'export PEGLIN_PATH=/full/path/to/Peglin' >> ~/.zshrc
  source ~/.zshrc
  ```
- **Fish** (`~/.config/fish/config.fish`):
  ```fish
  set -Ux PEGLIN_PATH /full/path/to/Peglin
  ```

---

### Verification
Verify that the variable is set correctly:

- **Windows (cmd):**
  ```cmd
  echo %PEGLIN_PATH%
  ```
- **Linux / macOS:**
  ```bash
  echo $PEGLIN_PATH
  ```

After setting, restart your development environment (Visual Studio, Rider, console) for the changes to take effect.