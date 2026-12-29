using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using TShockAPI;

namespace Anare.Terraria.TShock.Rename
{
    public class Commands
    {
        /// <summary>
        /// Initializes commands with a name, a specific permission, and a handler.
        /// </summary>
        public static void Initialize()
        {
            TShockAPI.Commands.ChatCommands.Add(new Command($"{Permissions.SelfPerm},{Permissions.OthersPerm}", Rename, "rename"));
            TShockAPI.Commands.ChatCommands.Add(new Command($"{Permissions.SelfPerm},{Permissions.OthersPerm}", Resetname, "resetname"));
        }

        /// <summary>
        /// We store players' previous nicknames here.
        /// </summary>
        private static readonly Dictionary<string, string> OldNames = new Dictionary<string, string>();

        /// <summary>
        /// Handler for the /rename command.
        /// </summary>
        /// <param name="args">Arguments; words that come after a command.</param>
        private static void Rename(CommandArgs args)
        {
            var plr = args.Player;

            if (args.Parameters.Count < 2)
            {
                ShowRenameHelp(plr);
                return;
            }

            string targetName = args.Parameters[0];
            string newName = args.Parameters[1];
            var players = TSPlayer.FindByNameOrID(targetName);
            if (players.Count == 0)
            {
                plr.SendErrorMessage($"Unable to find any players named \"{targetName}\"");
                return;
            }
            if (players.Count > 1)
            {
                plr.SendMultipleMatchError(players.Select(p => p.Name));
                return;
            }

            var target = players[0];

            if (target != plr && !plr.HasPermission(Permissions.OthersPerm))
            {
                plr.SendErrorMessage("You don't have permission to rename other players.");
                return;
            }

            if (target != plr && target.HasPermission(Permissions.NoRenamePerm))
            {
                plr.SendErrorMessage($"{target.Name} has protected their name from being changed.");
                return;
            }

            string oldName = target.Name;
            if (!OldNames.ContainsKey(target.UUID))
            {
                OldNames[target.UUID] = oldName;
            }

            target.TPlayer.name = newName;
            NetMessage.SendData((int)PacketTypes.PlayerInfo, -1, -1, NetworkText.FromLiteral(newName), target.Index);

            if (args.Silent)
            {
                if (target == plr)
                    plr.SendSuccessMessage($"You renamed yourself to {newName}.");
                else
                    plr.SendSuccessMessage($"You renamed {oldName} to {newName}.");
            }
            else
            {
                if (target == plr)
                {
                    if (target.TPlayer.Male)
                        TSPlayer.All.SendInfoMessage($"{oldName} renamed himself to {newName}.");
                    else
                        TSPlayer.All.SendInfoMessage($"{oldName} renamed herself to {newName}.");
                }
                else
                {
                    TSPlayer.All.SendInfoMessage($"{plr.Name} renamed {oldName} to {newName}.");
                }
            }
        }

        /// <summary>
        /// Handler for the /resetname command.
        /// </summary>
        /// <param name="args">Arguments; words that come after a command.</param>
        private static void Resetname(CommandArgs args)
        {
            var plr = args.Player;

            if (args.Parameters.Count < 1)
            {
                ShowResetNameHelp(plr);
                return;
            }

            string targetName = args.Parameters[0];
            var players = TSPlayer.FindByNameOrID(targetName);
            if (players.Count == 0)
            {
                plr.SendErrorMessage($"Unable to find any players named \"{targetName}\"");
                return;
            }
            if (players.Count > 1)
            {
                plr.SendMultipleMatchError(players.Select(p => p.Name));
                return;
            }

            var target = players[0];

            if (target != plr && !plr.HasPermission(Permissions.OthersPerm))
            {
                plr.SendErrorMessage("You don't have permission to rename other players.");
                return;
            }

            if (target != plr && target.HasPermission(Permissions.NoRenamePerm))
            {
                plr.SendErrorMessage($"{target.Name} has protected their name from being changed.");
                return;
            }

            if (!OldNames.TryGetValue(target.UUID, out string oldName))
            {
                plr.SendErrorMessage($"{target.Name} has no saved old name.");
                return;
            }

            string currentName = target.Name;

            target.TPlayer.name = oldName;
            NetMessage.SendData((int)PacketTypes.PlayerInfo, -1, -1, NetworkText.FromLiteral(oldName), target.Index);

            OldNames.Remove(target.UUID);

            if (args.Silent)
            {
                if (target == plr)
                    plr.SendSuccessMessage($"You reset your name to {oldName}.");
                else
                    plr.SendSuccessMessage($"You reset {currentName}'s name to {oldName}.");
            }
            else
            {
                if (target == plr)
                {
                    if (target.TPlayer.Male)
                        TSPlayer.All.SendInfoMessage($"{currentName} reset his name to {oldName}.");
                    else
                        TSPlayer.All.SendInfoMessage($"{currentName} reset her name to {oldName}.");
                }
                else
                {
                    TSPlayer.All.SendInfoMessage($"{plr.Name} reset {currentName}'s name to {oldName}.");
                }
            }
        }

        /// <summary>
        /// Shows /rename help in the chat to a player.
        /// </summary>
        /// <param name="plr">Player to whom the message is shown.</param>
        private static void ShowRenameHelp(TSPlayer plr)
        {
            /*
             * We use the vanilla style for TShock help messages, with the formatting based on gbuff and heal.
             * https://github.com/Pryaxis/TShock/blob/general-devel/TShockAPI/Commands.cs#L6597
             * https://github.com/Pryaxis/TShock/blob/general-devel/TShockAPI/Commands.cs#L6485
             */
            plr.SendMessage($"Rename Syntax and Example. {"Anare Plugin".Color(TShockAPI.Utils.BoldHighlight)}", Color.White);
            plr.SendMessage($"{"rename".Color(TShockAPI.Utils.BoldHighlight)} <{"player".Color(TShockAPI.Utils.RedHighlight)}> <{"name".Color(TShockAPI.Utils.PinkHighlight)}>", Color.White);
            plr.SendMessage($"Example usage: {"rename".Color(TShockAPI.Utils.BoldHighlight)} {plr.Name.Color(TShockAPI.Utils.RedHighlight)} {"VeryCoolName".Color(TShockAPI.Utils.PinkHighlight)}", Color.White);
            plr.SendMessage($"To execute this command silently, use {TShockAPI.Commands.SilentSpecifier.Color(TShockAPI.Utils.GreenHighlight)} instead of {TShockAPI.Commands.Specifier.Color(TShockAPI.Utils.RedHighlight)}", Color.White);
        }

        /// <summary>
        /// Shows /resetname help in the chat to a player.
        /// </summary>
        /// <param name="plr">Player to whom the message is shown.</param>
        private static void ShowResetNameHelp(TSPlayer plr)
        {
            plr.SendMessage($"Resetname Syntax and Example. {"Anare Plugin".Color(TShockAPI.Utils.BoldHighlight)}", Color.White);
            plr.SendMessage($"{"resetname".Color(TShockAPI.Utils.BoldHighlight)} <{"player".Color(TShockAPI.Utils.RedHighlight)}>", Color.White);
            plr.SendMessage($"Example usage: {"resetname".Color(TShockAPI.Utils.BoldHighlight)} {plr.Name.Color(TShockAPI.Utils.RedHighlight)}", Color.White);
            plr.SendMessage($"To execute this command silently, use {TShockAPI.Commands.SilentSpecifier.Color(TShockAPI.Utils.GreenHighlight)} instead of {TShockAPI.Commands.Specifier.Color(TShockAPI.Utils.RedHighlight)}", Color.White);
        }
    }
}