using System.Diagnostics;
using System.Media;
using System.Reflection;

namespace AotForms
{
    internal static class Config
    {





        public static void Notif()
        {


            if (!sound)
            {
                // Replace "YourNamespace.YourMP3File.mp3" with the correct namespace and file name
                Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Client.clicksound.wav");

                if (stream != null)
                {
                    using (SoundPlayer player = new SoundPlayer(stream))
                    {
                        player.Play();
                    }
                }
                else
                {

                }
            }

            else
            {


            }
        }


        internal static bool AimBot = false;
        internal static Keys AimbotKey = Keys.LButton;
        internal static bool AimBotLegit = false;
        internal static int AimBotMaxDistance = 200;
        internal static int expsize = 8;
        internal static int AimBotFov = 100;
        internal static int espran = 150;
        internal static bool CloseEnabled = false;

      //  internal static bool aimsilent360 = false;

        internal static bool UpPlayer = false;

        internal static bool ESPWeapon = false;
        internal static bool ESPWeaponIcon = false;

        internal static bool teli = false;
        internal static float AimBotSmooth1 = 16;
        internal static float test = 40f;
        internal static float test1 = 2f;
        public static float TeleportRange = 10;
        // Flag to toggle the particle effect on/off
        public static bool PARTICLE_OFF = false;
        internal static int EspLineThickNess = 1;
        public static float GlowRadius = 15;
        public static float FeatherAmount = 2f;
        public static float GlowOpacity = 0.02f;

       // internal static bool AimLock360 = false;

        internal static bool AimFov = false;
        internal static bool IgnoreKnocked = false;
        internal static bool Speed = false;
        internal static bool NoRecoil = false;
        internal static bool MagicBullet = false;
        internal static bool NoCache = false;
        internal static bool aimIsVisible = true;
        internal static bool StreamMode = false;
        internal static bool esptotalplyer = false;
        internal static bool FixEsp = false;

        internal static bool aimbot1 = false;
        internal static bool aimbot2 = false;
        internal static bool aimbot3 = false;
        internal static bool aimbot4 = false;


        internal static bool minimap = false;
        internal static bool fovbtn = false;
        internal static bool fovcircle = false;
        internal static bool AimLock = false;
        public static bool espupHasBeenSet = false;
        public static bool espupHasBeenSet1 = true;
        internal static bool ESPLine = false;
        internal static bool ESPLinegr = false;
        internal static bool ESPLineZigzag = false;

        internal static bool ESPLinegrf = false;
        internal static bool BoxGlow = false;
        internal static bool EspBottom = false;
        internal static bool EspUp = false;
        internal static Color ESPLineColor = Color.White;

        internal static bool espboxst = false;

        internal static bool ESPBox = false;
        internal static Color ESPBoxColor = Color.White;

        internal static bool ESPBox2 = false;
        internal static bool ESPDistance = false;
        internal static Color ESPFillBoxColor = Color.White;
        internal static bool ESPName = false;
        internal static Color ESPNameColor = Color.White;

        internal static bool ESPHealth = false;
        internal static Color ESPHeath = Color.White;

        internal static bool ESPSkeleton = false;
        internal static Color ESPSkeletonColor = Color.White;

        internal static bool ESPFillBox = false;


        internal static bool ESPCorner = false;
        internal static bool ESPCornerColor = false;

        internal static bool ESPInfo = false;

        internal static bool ESPFove = false;
        internal static bool espbg = false;
        internal static bool Aimfovc = false;
        internal static Color Aimfovcolor = Color.White;

        internal static bool espcfx = false;
        internal static bool sound = false;
        // New configuration option for aimbot mode
        internal static string AimBotMode = "Aggressive"; // Default to "normal" mode
        internal static int AimBotSmooth = 0;
        internal static float AimSmoothness = 0f;
        internal static int thread = 20;
        public static string AimTargetPart { get; set; } = "Head"; // Valor padrão
        internal static bool FastReload = false;

        internal static bool Silent = false;








        internal static bool enableAimBot = false;

        internal static bool SilentAim = false;




        internal static bool AimBotRage = false;
      //  internal static AimBotType AimBotType;



        internal static TargetingMode TargetingMode = TargetingMode.ClosestToCrosshair;
        internal static TargetingMode TargetingMode1 = TargetingMode.Target360;
        internal static TargetingMode TargetingMode2 = TargetingMode.ClosestToPlayer;
        internal static TargetingMode TargetingMode3 = TargetingMode.LowestHealth;


          

    }

    public enum TargetingMode
    {
        ClosestToCrosshair,
        Target360,
        ClosestToPlayer,
        LowestHealth,
    }


  





}
