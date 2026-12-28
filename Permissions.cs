namespace Anare.Terraria.TShock.Rename
{
    public static class Permissions
    {
        /// <summary>
        /// Used for the /rename and /resetname commands.
        /// </summary>
        public const string SelfPerm = "rename.self";

        /// <summary>
        /// Permission to edit other players' names.
        /// </summary>
        public const string OthersPerm = "rename.others";

        /// <summary>
        /// Prevents others from editing your name.
        /// </summary>
        public const string NoRenamePerm = "rename.norename";
    }
}
