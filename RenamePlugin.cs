using Terraria;
using TerrariaApi.Server;

namespace Anare.Terraria.TShock.Rename
{
    /// <summary>
    /// Plugin entry point; this is where we initialize commands and hooks, and provide information about the plugin, such as its version, author, name, etc.
    /// </summary>
    [ApiVersion(2, 1)]
    public class PingPlugin : TerrariaPlugin
    {
        public PingPlugin(Main game) : base(game) { }
        public override string Name => "Rename";
        public override Version Version => new(2026, 12, 28);
        public override string Author => "andreyaree";
        public override string Description => "Changes nickname";

        /// <summary>
        /// Loads methods when the plugin is loaded.
        /// </summary>
        public override void Initialize() => Commands.Initialize();

        /// <summary>
        /// Frees resources when unloading a plugin.
        /// </summary>
        /// <param name="disposing">Flag that indicates where Dispose() was called from; if true, then it was called explicitly.</param>
        protected override void Dispose(bool disposing) => base.Dispose(disposing);
    }
}
