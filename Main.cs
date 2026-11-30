using System;
using MelonLoader;

[assembly: MelonInfo(typeof(CrystalLeather.Main), "CrystalLeather", "1.1.2", "Cheeto35")]
#if QUEST
[assembly: MelonGame("Alta", "Att_Quest")]
#else
[assembly: MelonGame("Alta", "A Township Tale")]
#endif

namespace CrystalLeather
{
    public class Main : MelonMod
    {
        public static MelonLogger.Instance Log;
        public static bool IsServer;

        public override void OnInitializeMelon()
        {
            Log = LoggerInstance;
#if QUEST
            // The Quest game is only ever a player's game. Servers run the PC version.
            IsServer = false;
            Log.Msg("CrystalLeather 1.1.2 starting (quest)");
#else
            IsServer = ApplicationManager.IsHeadless
                || CommandLineArguments.Contains(CommandLineArguments.StartServerArgument);
            Alta.Console.CommandService.CommandCollection.Collect(typeof(Main).Assembly);
            Log.Msg("CrystalLeather 1.1.2 starting (" + (IsServer ? "server" : "client") + ")");
#endif
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            CrystalMaterial.Register();
            WyrmPrefabs.Register();
        }

        static float _nextPrefabTry;

        public override void OnUpdate()
        {
            try { WyrmVariants.Tick(); } catch (Exception e) { Log.Error("wyrms: " + e); }
            if (IsServer) return;
            // On Quest the crystal wyrm isn't loaded yet when the creature list is first set up, so keep trying until
            // green and purple are made. Without them, the server's green and purple wyrms are invisible there.
            if (!WyrmPrefabs.Ready && UnityEngine.Time.time >= _nextPrefabTry)
            {
                _nextPrefabTry = UnityEngine.Time.time + 2f;
                try { WyrmPrefabs.Register(); } catch (Exception e) { Log.Error("wyrm prefabs: " + e); }
            }
            try { CrystalMaterial.TryUpgradeLook(); } catch (Exception e) { Log.Error("look: " + e); }
            try { GlowManager.Tick(); } catch (Exception e) { Log.Error("glow: " + e); }
        }
    }
}
