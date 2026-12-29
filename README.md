![Static Badge](https://img.shields.io/badge/TShock-6.2.1-blue) ![Static Badge](https://img.shields.io/badge/License-GNU_GPL_v3-blue)
## <img width="28" height="30" alt="image" src="https://github.com/user-attachments/assets/019544a3-0778-453d-907c-521048cce89c"/> About Plugin
This plugin implements a command for changing a player's in-game name in Terraria.
The plugin is developed using __.NET 9__, based on TShock source code, and follows its standard plugin style.
Was developed for the [Anare Terraria server](https://terraria-servers.com/server/5633/).

*Features:*
<table width="100%">
  <tr>
    <td align="center" valign="middle" width="50%">
      <img width="480" src="https://github.com/user-attachments/assets/4d447dc7-cf70-4c34-ac60-17611dfc1cb6" alt="Rename help" />
    </td>
    <td align="center" valign="middle" width="50%">
      <img width="480" src="https://github.com/user-attachments/assets/a1b7ebf1-cb3c-444f-b13b-bdf495e43fe1" alt="Resetname help" />
    </td>
  </tr>
</table>

## <img width="32" height="28" alt="image" src="https://github.com/user-attachments/assets/ea551194-73c8-4ec1-ae6f-243e2eca75c9"/> Architecture
The plugin is divided into separate elements:
| Element | Description |
| --- | --- |
| `PingPlugin.cs` | Plugin entry point — inherits `TerrariaPlugin`, calls `Commands.Initialize()` on load, and disposes cleanly. |
| `Commands.cs` | Registers `/rename` and `/resetname`, handles permission checks, name changes via the `PlayerInfo` packet, and help output. |
| `Permissions.cs` | Defines the `rename.self`, `rename.others`, and `rename.norename` permission constants. |

## <img width="22" height="28" alt="image" src="https://github.com/user-attachments/assets/d4d6a276-6050-48b2-a872-3a8d005cc198" /> How to Install
Place the [plugin's .dll](https://github.com/andreyaree/Rename/releases) file inside the `ServerPlugins` directory (File `TShockAPI.dll` is also located there).

## <img width="32" height="26" alt="image" src="https://github.com/user-attachments/assets/1f095bbb-bd1f-431c-8bd9-1458ff58222b"/> How to Use
Open the chat and start your command with `/` if you want others to be notified of your change; if you prefer not to notify them, start the command with `.` instead. Then, specify the target and the new name. For example:
> .rename Character VeryCoolName

To reset the name:
> .resetname VeryCoolName

*Don't forget to grant the `rename.self` permission so that a player can at least rename themselves.*
| Command | Permission | Description |
|---|---|---|
| /rename | rename.self, rename.others | Renames the specified player to the given name, but will not do so if the target has the `rename.norename` permission. |
| /resetname | rename.self, rename.others | Resets the specified player's modified name back to the original one. |
| | rename.norename | Prevents other players from changing the in-game name of the user who holds this permission. |
