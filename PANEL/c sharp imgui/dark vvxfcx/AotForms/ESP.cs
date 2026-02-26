using AotForms;
using ImGuiNET;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using static AotForms.WinAPI;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;

namespace AotForms
{// At the top of your ESP rendering class/file
    public static class FontManager
    {
        public static ImFontPtr SmallFont;
        public static ImFontPtr BigFont;
    }

    internal class ESP : ClickableTransparentOverlay.Overlay
    {
        int EnemyCount = 0;
        IntPtr hWnd;
        IntPtr HDPlayer;
        private Vector4 lineColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
        private Vector4 fovColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
        private Vector4 boxColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
        private Vector4 fillboxColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
        private Vector4 skeletonColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
        private bool isAutoRefreshChecked = false;
        private int selectedBoxIndex = 0;

        private readonly string[] _comboItems2 = { "Closest To Crosshair", "Target 360", "Closest player", "Lowest health" };
        private readonly string[] _comboItems1 = { "Silent Aim", "Aimbot Rage(Risky)" };
        private readonly string[] _comboItems = { "Top", "Center", "Bottom" };
        private readonly string[] _headerItems = { "Aim", "Esp", "Colors", "Extras", "Misc" };
        private int _selectedHeader, _comboBox, _comboBox1, _comboBox2;

        private bool isAutoRefreshActive = false; private async void autorefresh_Tick(object sender, EventArgs e)
        {
            while (isAutoRefreshActive) // Stop the loop if the flag is false
            {
                InternalMemory.Cache = new();
                Core.Entities = new();

                await Task.Delay(1000); // Wait for 1 second before looping again
            }
        }

        protected override unsafe void Render()
        {
            RenderImgui();

            if (!Core.HaveMatrix) return;

            CreateHandle();
            string text = "CLOUD ENGINE";

            var windowWidth = Core.Width;
            var windowHeight = Core.Height;
            var textSize = ImGui.CalcTextSize(text);
            var textPosX = (windowWidth - textSize.X) / 2;
            var textPosY = 80;
            uint textColor = ImGui.ColorConvertFloat4ToU32(new Vector4(1.0f, 1.0f, 1.0f, 1.0f));
            uint shadowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0.0f, 0.0f, 0.0f, 0.5f));

            var drawList = ImGui.GetForegroundDrawList();

            ImGui.GetForegroundDrawList().AddText(new Vector2(Core.Width / 2f - 40, 40), (ColorToUint32(Color.White)), $"Enemy - {EnemyCount}");
            // Draw the text multiple times to simulate bold effect

            EnemyCount = Core.Entities.Values.Count(entity => !entity.IsDead && entity.IsKnown);
            drawList.AddText(new Vector2(textPosX, textPosY), textColor, text); // Final main text

            if (Config.Aimfovc)
            {
                // Draw a single glow layer
                uint glowColor = ColorToUint32(Color.FromArgb((int)(1f * 255), Config.Aimfovcolor));
                DrawSmoothCircle(Config.AimBotFov, glowColor, 1.0f);
            }

            var tmp = Core.Entities;

            // Handle window styles
            string windowName = "Overlay";
            hWnd = FindWindow(null, windowName);
            HDPlayer = FindWindow("BlueStacksApp", null);

            if (hWnd != IntPtr.Zero)
            {
                long extendedStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
                SetWindowLong(hWnd, GWL_EXSTYLE, (extendedStyle | WS_EX_TOOLWINDOW) & ~WS_EX_APPWINDOW);
            }
            else
            {
                Console.WriteLine("The window was not found.");
            }






            Vector2 sharedCirclePosition = new Vector2(0, 0);

            sharedCirclePosition = new Vector2(windowWidth / 2f, 30);

            // DrawFilledCircle(sharedCirclePosition, 5.0f);

            if (Config.minimap)
            {
                DrawMinimap();
            }

            foreach (var entity in tmp.Values)
            {

                if (entity.IsDead || !entity.IsKnown)
                {
                    continue;
                }
                var dist = Vector3.Distance(Core.LocalMainCamera, entity.Head);

                if (dist > Config.espran) continue;

                var headScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Head, Core.Width, Core.Height);
                var bottomScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Root, Core.Width, Core.Height);

                if (headScreenPos.X < 1 || headScreenPos.Y < 1) continue;
                if (bottomScreenPos.X < 1 || bottomScreenPos.Y < 1) continue;

                float CornerHeight = Math.Abs(headScreenPos.Y - bottomScreenPos.Y);
                float CornerWidth = (float)(CornerHeight * 0.65);

                if (Config.ESPLine)
                {
                    Vector2 lineStart = Config.EspUp
                        ? new Vector2(Core.Width / 2f, 25f)
                        : (Config.EspBottom
                            ? new Vector2(Core.Width / 2f, Core.Height - 25f)
                            : new Vector2(Core.Width / 2f, Core.Height / 2f));

                    Vector2 lineEnd = new Vector2(headScreenPos.X, headScreenPos.Y);

                    float increasedGlowRadius = Config.GlowRadius * 2f;

                    if (entity.IsKnocked)
                    {
                        DrawGlowLine(lineStart, lineEnd, ColorToUint32(Color.Red), 1f, increasedGlowRadius, Config.FeatherAmount, Config.GlowOpacity);
                    }
                    else
                    {
                        
                        if (Config.ESPLinegr) //gradient straight
                        {
                            DrawGradientlineV2(lineStart, lineEnd, 1.5f, 10f, 1.5f, 1f, true);
                        }
                        else if (Config.ESPLinegrf) //gradient straight
                        {
                            DrawGradientLineV3(lineStart, lineEnd, 2.5f, true);

                        }
                        else // Default straight glow line
                        {
                            DrawGlowLine(lineStart, lineEnd, ColorToUint32(Config.ESPLineColor), 1f, increasedGlowRadius, Config.FeatherAmount, Config.GlowOpacity);
                        }
                    }

                    if (Config.EspUp) DrawFilledCircle(25f, 3.0f);
                    if (Config.EspBottom) DrawFilledCircle(Core.Height - 25f, 3.0f);

                    // Rotating crosshair
                    float rotationSpeed = 0.1f;
                    float angle = (float)(Environment.TickCount * rotationSpeed % 360);
                    float angleRad = MathF.PI * angle / 180f;
                    float crosshairLength = 10f;

                    Vector2 crosshairTop = new Vector2(Core.Width / 2f + crosshairLength * MathF.Cos(angleRad), Core.Height / 2f - crosshairLength * MathF.Sin(angleRad));
                    Vector2 crosshairBottom = new Vector2(Core.Width / 2f - crosshairLength * MathF.Cos(angleRad), Core.Height / 2f + crosshairLength * MathF.Sin(angleRad));
                    Vector2 crosshairLeft = new Vector2(Core.Width / 2f - crosshairLength * MathF.Sin(angleRad), Core.Height / 2f - crosshairLength * MathF.Cos(angleRad));
                    Vector2 crosshairRight = new Vector2(Core.Width / 2f + crosshairLength * MathF.Sin(angleRad), Core.Height / 2f + crosshairLength * MathF.Cos(angleRad));

                    // Optional: uncomment if you want crosshair
                    // drawList.AddLine(crosshairTop, crosshairBottom, ColorToUint32(Color.Red), 2f);
                    // drawList.AddLine(crosshairLeft, crosshairRight, ColorToUint32(Color.Red), 2f);
                }




                if (Config.ESPWeapon)
                {
                    DrawWeaponTextESP(entity, headScreenPos, CornerHeight);
                }

                if (Config.ESPWeaponIcon)
                {
                    Vector2 fixedNameSize = new Vector2(95, 16);

                    if (headScreenPos.X >= 0 && headScreenPos.Y >= 0 && headScreenPos.X <= Core.Width && headScreenPos.Y <= Core.Height)
                    {
                        Vector2 namePos = new Vector2(headScreenPos.X - fixedNameSize.X / 2, headScreenPos.Y - fixedNameSize.Y - 15);

                        var imagepath = $"C:\\Users\\nargi\\Downloads\\REMEMBER THE NAME MIRROR\\REMEMBER THE NAME MIRROR\\weaponwhitebyNATIONCHEATS\\{entity.WeaponName.ToLower()}.png";


                        try
                        {
                            IntPtr imagehandle;
                            AddOrGetImagePointer(imagepath, true, out imagehandle, out var width, out var height);
                            {
                                Vector2 iconSize = new Vector2(60, 20);
                                Vector2 iconPos = new Vector2(namePos.X + (fixedNameSize.X - iconSize.X) / 2, namePos.Y - iconSize.Y - 2);
                                ImGui.GetForegroundDrawList().AddImage(imagehandle, iconPos, iconPos + iconSize);
                            }
                        }
                        catch { }
                    }
                }

                if (Config.ESPFillBox)
                {
                    Color topColor = Color.FromArgb((int)(0.1f * 255), Config.ESPFillBoxColor);
                    Color bottomColor = Color.FromArgb((int)(0.75f * 255), Config.ESPFillBoxColor);

                    DrawGradientBox(
                        headScreenPos.X - (CornerWidth / 2),
                        headScreenPos.Y,
                        CornerWidth,
                        CornerHeight,
                        topColor,
                        bottomColor
                    );
                }


                if (Config.ESPBox2)
                {
                    uint boxColor = ColorToUint32(Config.ESPBoxColor);

                    float width = CornerWidth;
                    float height = CornerHeight;
                    uint color = ColorToUint32(Config.ESPBoxColor); // Base color for the box
                    float thickness = 1f; // Box line thickness

                    // Define common glow parameters for both full box and corners
                    float glowRadius = 15f; // Adjust the glow radius as needed
                    float feather = 2f; // Feather effect for the glow
                    float glowOpacityMultiplier = 2f; // Increased glow opacity for better effect

                    // Calculate the position for the top-left corner of the box
                    Vector2 topLeft = new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y);

                    // Draw the glowing full box first
                    // DrawGlowFullBox(topLeft, CornerWidth, CornerHeight, boxColor, 1f, glowRadius, feather);

                    // Draw the main 3D box with matching glow parameters
                    Draw3dBox(topLeft.X, topLeft.Y, CornerWidth, CornerHeight, boxColor, 1f, Config.BoxGlow ? glowRadius : 0f, feather, glowOpacityMultiplier);
                    DrawGlowCorneredBox(topLeft, width, height, color, thickness, glowRadius, feather);

                }


                if (Config.ESPBox)
                {
                    // Placeholder values (replace with actual values from your program)
                    Vector2 topLeft = new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y);
                    float width = CornerWidth;
                    float height = CornerHeight;
                    uint color = ColorToUint32(Config.ESPBoxColor); // Base color for the box
                    float thickness = 1f; // Box line thickness

                    // Common glow parameters for the corner glow
                    float glowRadius = 15f; // Adjust this value for desired glow effect size
                    float feather = 2f; // Feathering effect for glow

                    // Call the method to draw the glow cornered box
                    DrawGlowCorneredBox(topLeft, width, height, color, thickness, glowRadius, feather);
                }

                var nameText = string.IsNullOrWhiteSpace(entity.Name) ? "Game Bot" : entity.Name;
                var namePosition = new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y - 25);
                var nameSize = ImGui.CalcTextSize($"{MathF.Round(dist)}M" + nameText);

                if (Config.espbg)
                {
                    //// Draw the black background with 50% opacity
                    //drawList.AddRectFilled(
                    //    namePosition - new Vector2(10, 4), // Padding for background
                    //    namePosition + nameSize + new Vector2(6, 4), // Padding for background
                    //    ColorToUint32(Color.FromArgb((int)(0.8f * 255), 0, 0, 0)) // Black with 50% opacity
                    //);

                    //// Draw the red stroke (border)
                    //drawList.AddRect(
                    //    namePosition - new Vector2(10, 4), // Padding for stroke
                    //    namePosition + nameSize + new Vector2(6, 4), // Padding for stroke
                    //    ColorToUint32(Color.FromArgb((int)(1f * 255), 100, 0, 0)), // Red stroke
                    //    0.2f, // No rounding on corners
                    //    ImDrawFlags.None,
                    //    0.05f // Stroke thickness
                    //);
                }

                if (Config.ESPName)
                {
                    // Draw the name directly with no outline
                    //  ImGui.GetForegroundDrawList().AddText(namePosition, ColorToUint32(Config.ESPLineColor), nameText);
                    if (headScreenPos.X >= 0 && headScreenPos.Y >= 0 && headScreenPos.X <= Core.Width && headScreenPos.Y <= Core.Height)
                    {
                        Vector2 textSizeName = ImGui.CalcTextSize(entity.Name);
                        Vector2 namePos = new Vector2(headScreenPos.X - textSizeName.X / 2, headScreenPos.Y - textSizeName.Y - 5);

                        ImGui.GetForegroundDrawList().AddText(namePos, ColorToUint32(Config.ESPNameColor), entity.Name);
                    }
                }


                if (Config.ESPDistance)
                {
                    // Create the distance string
                    string distanceText = $"{MathF.Round(dist)} M";

                    // Estimate text width (average character width = 8px)
                    float estimatedTextWidth = distanceText.Length * 8f;

                    // Center the text based on screen position
                    Vector2 distancePosition = new Vector2(bottomScreenPos.X + 1 - (estimatedTextWidth / 2), bottomScreenPos.Y + 15f);

                    // Draw the distance text directly (yellow or any other configured color)
                    ImGui.GetForegroundDrawList().AddText(distancePosition, ColorToUint32(Config.ESPLineColor), distanceText);
                }



                if (Config.ESPHealth)
                {
                    // Define Bar Position (Adjusted for better spacing)
                    Vector2 boxTopLeft = new Vector2(headScreenPos.X - (CornerWidth / 2), headScreenPos.Y);
                    Vector2 boxBottomRight = new Vector2(headScreenPos.X + (CornerWidth / 2), headScreenPos.Y + CornerHeight);
                    Vector2 barPos = new Vector2(boxBottomRight.X + 4, boxTopLeft.Y); // Adjusted to the left slightly

                    var vList = ImGui.GetForegroundDrawList();

                    // Dynamic Health Percentage Calculation (Using 200 max HP)
                    float healthPercentage = Math.Clamp((float)entity.Health / 200f, 0f, 1f);
                    float barHeight = CornerHeight * healthPercentage;

                    // **More Vivid & Clean Colors**
                    Vector4 startColor = new Vector4(0.0f, 1.0f, 0.0f, 1.0f); // Neon Green
                    Vector4 midColor = new Vector4(1.0f, 0.65f, 0.0f, 1.0f); // Bright Orange
                    Vector4 endColor = new Vector4(1.0f, 0.0f, 0.0f, 1.0f); // Deep Red
                    Vector4 barColor;

                    // Dynamic Color Calculation (Green → Orange → Red)
                    if (healthPercentage > 0.6f)
                        barColor = Vector4.Lerp(startColor, midColor, (1.0f - healthPercentage) * 2.5f);
                    else
                        barColor = Vector4.Lerp(midColor, endColor, (0.6f - healthPercentage) * 1.66f);

                    // If knocked, set to Green (Full HP)
                    if (entity.IsKnocked)
                        barColor = startColor;

                    uint barColorUint = ImGui.ColorConvertFloat4ToU32(barColor);

                    // **🔥 Fixed Gradient Calculation Based on Health Percentage**
                    for (int i = 0; i < (int)barHeight; i++)
                    {
                        float t = (float)i / barHeight;
                        Vector4 gradientColor = Vector4.Lerp(startColor, endColor, 1.0f - t);

                        // Brighter color for glow
                        Vector4 glowColor = new Vector4(
                            Math.Min(gradientColor.X * 1.5f, 1.0f),
                            Math.Min(gradientColor.Y * 1.5f, 1.0f),
                            Math.Min(gradientColor.Z * 1.5f, 1.0f),
                            0.3f // Lower alpha for outer glow
                        );

                        // Convert to ImU32
                        uint gradientColorUint = ImGui.ColorConvertFloat4ToU32(gradientColor);
                        uint glowColorUint = ImGui.ColorConvertFloat4ToU32(glowColor);

                        Vector2 lineStart = new Vector2(barPos.X, barPos.Y + CornerHeight - i);
                        Vector2 lineEnd = new Vector2(barPos.X + 1, barPos.Y + CornerHeight - i + 1);

                        // Draw outer glow (slightly larger & transparent)
                        vList.AddRectFilled(new Vector2(lineStart.X - 2, lineStart.Y - 1),
                                             new Vector2(lineEnd.X + 2, lineEnd.Y + 1),
                                             glowColorUint, 1.0f);

                        // Draw actual gradient bar pixel
                        vList.AddRectFilled(lineStart, lineEnd, gradientColorUint);
                    }

                    // **🔥 Fixed HP Text (Larger, Better Positioned & Shadowed)**
                    string healthText = $"{entity.Health} HP";
                    // Health Text Position (above the name)
                    Vector2 healthTextPos = new Vector2(namePosition.X, namePosition.Y - 14); // Move up from name

                    // Health Text Outline (Shadow)
                    //uint textOutlineColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0, 0, 0, 1.0f));
                    //vList.AddText(healthTextPos + new Vector2(1, 1), textOutlineColor, healthText); // Shadow
                    vList.AddText(healthTextPos, barColorUint, healthText); // Main Colored Text
                }

                if (Config.ESPSkeleton)
                {
                    DrawSkeleton(entity);
                }
            }
        }

        private void DrawMinimap()
        {
            const int detectionRange = 250;
            const float baseRadius = 100f;
            const float playerMarkerSize = 5.0f;
            const float enemyMarkerSize = 4.0f;
            const float margin = 20f;

            float minimapRadius = baseRadius * (detectionRange / 250f);
            Vector2 minimapCenter = new Vector2(margin + minimapRadius, Core.Height - minimapRadius - margin);

            float cameraYaw = -GetCameraYaw(); // Negative to match world rotation
            float cosYaw = MathF.Cos(cameraYaw);
            float sinYaw = MathF.Sin(cameraYaw);

            ImDrawListPtr drawList = ImGui.GetBackgroundDrawList();

            // Background + Border
            drawList.AddCircleFilled(minimapCenter, minimapRadius, ColorToUint32(Color.FromArgb(150, 15, 15, 15)));
            drawList.AddCircle(minimapCenter, minimapRadius, ColorToUint32(Color.White), 64, 1.0f);

            // Grid Circles
            uint gridColor = ColorToUint32(Color.FromArgb(40, 255, 255, 255));
            for (int i = 1; i <= 3; i++)
            {
                drawList.AddCircle(minimapCenter, minimapRadius * i / 3f, gridColor, 64, 0.5f);
            }

            // Compass letters (rotated with yaw)
            string[] compass = { "N", "E", "S", "W" };
            for (int i = 0; i < 4; i++)
            {
                float angle = -MathF.PI / 2 + i * MathF.PI / 2 + cameraYaw; // rotate compass labels
                Vector2 pos = minimapCenter + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * (minimapRadius - 12f);
                drawList.AddText(pos - new Vector2(4, 4), ColorToUint32(Color.White), compass[i]);
            }

            // Player center + arrow (fixed upward)
            drawList.AddCircleFilled(minimapCenter, playerMarkerSize, ColorToUint32(Color.Cyan));
            Vector2 arrowTip = minimapCenter + new Vector2(0, -1) * (playerMarkerSize + 6f);
            drawList.AddLine(minimapCenter, arrowTip, ColorToUint32(Color.Cyan), 1.5f);

            // Count detected enemies
            int detectedEnemies = Core.Entities.Values.Count(e =>
                !e.IsDead && Vector3.Distance(Core.LocalMainCamera, e.Head) <= detectionRange);

            // Text above minimap
            string detectedText = $"Detected: {detectedEnemies}";
            ImGui.PushFont(FontManager.BigFont);
            Vector2 textSize = ImGui.CalcTextSize(detectedText);
            Vector2 textPos = new Vector2(minimapCenter.X - textSize.X / 2, minimapCenter.Y - minimapRadius - textSize.Y - 10);

            // Shadow text
            uint shadowColor = ColorToUint32(Color.FromArgb(180, 0, 0, 0));
            Vector2[] offsets = { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) };
            foreach (var offset in offsets)
                drawList.AddText(textPos + offset, shadowColor, detectedText);

            drawList.AddText(textPos, ColorToUint32(Color.White), detectedText);
            ImGui.PopFont();

            // Draw enemies on minimap
            foreach (var entity in Core.Entities.Values)
            {
                if (entity.IsDead) continue;

                float distance = Vector3.Distance(Core.LocalMainCamera, entity.Head);
                if (distance > detectionRange) continue;

                Vector3 relative = entity.Head - Core.LocalMainCamera;

                // Apply map rotation
                float rotatedX = relative.X * cosYaw - relative.Z * sinYaw;
                float rotatedY = relative.X * sinYaw + relative.Z * cosYaw;

                float scale = minimapRadius / detectionRange;
                Vector2 minimapPos = new Vector2(
                    minimapCenter.X + rotatedX * scale,
                    minimapCenter.Y - rotatedY * scale
                );

                if (Vector2.Distance(minimapCenter, minimapPos) <= minimapRadius)
                {
                    uint color = entity.IsKnown
                        ? (entity.IsKnocked ? ColorToUint32(Color.Yellow) : ColorToUint32(Color.Red))
                        : ColorToUint32(Color.Blue);

                    drawList.AddCircleFilled(minimapPos, enemyMarkerSize, color);
                }
            }
        }





        private float GetCameraYaw()
        {
            return MathF.Atan2(Core.CameraMatrix.M31, Core.CameraMatrix.M33);
        }

        void DrawTextWithOutline(Vector2 pos, string text, uint textColor, uint outlineColor)
        {
            var vList = ImGui.GetForegroundDrawList();

            // Desenhar contorno
            vList.AddText(new Vector2(pos.X - 1, pos.Y), outlineColor, text);
            vList.AddText(new Vector2(pos.X + 1, pos.Y), outlineColor, text);
            vList.AddText(new Vector2(pos.X, pos.Y - 1), outlineColor, text);
            vList.AddText(new Vector2(pos.X, pos.Y + 1), outlineColor, text);

            // Desenhar texto principal
            vList.AddText(pos, textColor, text);
        }

        public void DrawGlowLine(Vector2 start, Vector2 end, uint color, float thickness, float glowRadius, float feather, float glowOpacityMultiplier)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Outer glow layers for the line
            for (float i = glowRadius; i > 0; i -= feather)
            {
                float alpha = colorVec.W * (i / glowRadius) * glowOpacityMultiplier;
                alpha = Clamp(alpha, 0, 1);

                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Draw the glow for the line
                drawList.AddLine(start, end, glowColor, thickness + (glowRadius - i) * 0.5f);
            }

            // Main line at the center
            drawList.AddLine(start, end, color, thickness);

            // Draw start and end glows as circles
            for (float i = glowRadius; i > 0; i -= feather)
            {
                float alpha = colorVec.W * (i / glowRadius) * glowOpacityMultiplier;
                alpha = Clamp(alpha, 0, 1);

                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Draw circles at the start and end points
                float radius = thickness / 2 + (glowRadius - i) * 0.5f;
                drawList.AddCircleFilled(start, radius, glowColor);
                drawList.AddCircleFilled(end, radius, glowColor);
            }

            // Draw rounded corners for the main line
            drawList.AddCircleFilled(start, thickness / 2, color);
            drawList.AddCircleFilled(end, thickness / 2, color);
        }

        public void DrawGradientline(Vector2 start, Vector2 end, float thickness, float glowRadius, float feather, float glowOpacityMultiplier, bool animatedGradient = false)
        {
            var drawList = ImGui.GetBackgroundDrawList();

            if (animatedGradient)
            {
                int segments = 60;
                float speed = 0.0002f; // color animation sppeddddddd
                float waveFrequency = 50f; // curve num
                float waveAmplitude = 30f; // curve depth 
                float timeShift = Environment.TickCount * speed;

                Vector2 direction = end - start;
                float length = direction.Length();
                Vector2 unitDirection = Vector2.Normalize(direction);
                Vector2 perpendicular = new Vector2(unitDirection.Y, -unitDirection.X); 

              
                float maxCurl = waveAmplitude;

                for (int i = 0; i < segments; i++)
                {
                    float t1 = i / (float)segments;
                    float t2 = (i + 1) / (float)segments;

                    Vector2 segBase1 = Vector2.Lerp(start, end, t1);
                    Vector2 segBase2 = Vector2.Lerp(start, end, t2);

                  
                    float curlAmount1 = MathF.Sin(t1 * MathF.PI) * maxCurl; 
                    float curlAmount2 = MathF.Sin(t2 * MathF.PI) * maxCurl;

                  
                    Vector2 segStart = segBase1 + perpendicular * curlAmount1;
                    Vector2 segEnd = segBase2 + perpendicular * curlAmount2;

                    
                    float hue1 = (t1 + timeShift) % 1f;
                    float hue2 = (t2 + timeShift) % 1f;

                    Vector4 colorVec1 = HSVtoRGB(hue1, 1f, 1f);
                    Vector4 colorVec2 = HSVtoRGB(hue2, 1f, 1f);

                    uint col1 = ImGui.ColorConvertFloat4ToU32(colorVec1);
                    uint col2 = ImGui.ColorConvertFloat4ToU32(colorVec2);

                  
                    drawList.AddLine(segStart, segEnd, col1, thickness);
                }
            }
            else
            {
               
            }
        }


        public void DrawGradientlineV2(Vector2 start, Vector2 end, float thickness, float glowRadius, float feather, float glowOpacityMultiplier, bool animatedGradient = false)
        {
            var drawList = ImGui.GetBackgroundDrawList();

            if (animatedGradient)
            {
                int segments = 60;
                float speed = 0.0002f; // Controls color animation
                float timeShift = Environment.TickCount * speed;

                for (int i = 0; i < segments; i++)
                {
                    float t1 = i / (float)segments;
                    float t2 = (i + 1) / (float)segments;

                    Vector2 segStart = Vector2.Lerp(start, end, t1);
                    Vector2 segEnd = Vector2.Lerp(start, end, t2);

                    float hue1 = (t1 + timeShift) % 1f;
                    float hue2 = (t2 + timeShift) % 1f;

                    Vector4 colorVec1 = HSVtoRGB(hue1, 1f, 1f);
                    Vector4 colorVec2 = HSVtoRGB(hue2, 1f, 1f);

                    uint col1 = ImGui.ColorConvertFloat4ToU32(colorVec1);
                    uint col2 = ImGui.ColorConvertFloat4ToU32(colorVec2);

                    drawList.AddLine(segStart, segEnd, col1, thickness);
                }
            }
            else
            {
                // Fallback non-animated single gradient or solid color line
                uint color = ImGui.ColorConvertFloat4ToU32(new Vector4(1f, 1f, 1f, 1f)); // white as fallback
                drawList.AddLine(start, end, color, thickness);
            }
        }



        public void DrawGradientLineV3(Vector2 start, Vector2 end, float thickness = 2.0f, bool animatedGradient = true)
        {
            var drawList = ImGui.GetBackgroundDrawList();

            int segments = 100; // More segments = smoother gradient
            float timeShift = animatedGradient ? Environment.TickCount * 0.00025f : 0f;

            for (int i = 0; i < segments; i++)
            {
                float t1 = i / (float)segments;
                float t2 = (i + 1) / (float)segments;

                Vector2 segStart = Vector2.Lerp(start, end, t1);
                Vector2 segEnd = Vector2.Lerp(start, end, t2);

                float hue1 = (t1 + timeShift) % 1f;
                float hue2 = (t2 + timeShift) % 1f;

                Vector4 color1 = HSVtoRGB(hue1, 1f, 1f);
                Vector4 color2 = HSVtoRGB(hue2, 1f, 1f);

                // Optional: Add alpha blending at start and end of line for a fade-in/fade-out look
                float fadeFactor1 = MathF.Sin(t1 * MathF.PI); // smooth fade in/out
                float fadeFactor2 = MathF.Sin(t2 * MathF.PI);

                color1.W *= fadeFactor1; // apply fade to alpha
                color2.W *= fadeFactor2;

                uint col1 = ImGui.ColorConvertFloat4ToU32(color1);
                uint col2 = ImGui.ColorConvertFloat4ToU32(color2);

                drawList.AddLine(segStart, segEnd, col1, thickness);
            }
        }





        public Vector4 HSVtoRGB(float h, float s, float v)
        {
            int i = (int)(h * 6);
            float f = h * 6 - i;
            float p = v * (1 - s);
            float q = v * (1 - f * s);
            float t = v * (1 - (1 - f) * s);
            i = i % 6;

            return i switch
            {
                0 => new Vector4(v, t, p, 1f),
                1 => new Vector4(q, v, p, 1f),
                2 => new Vector4(p, v, t, 1f),
                3 => new Vector4(p, q, v, 1f),
                4 => new Vector4(t, p, v, 1f),
                _ => new Vector4(v, p, q, 1f)
            };
        }



        // Custom clamp function
        private float Clamp(float value, float min, float max)
        {
            return (value < min) ? min : (value > max) ? max : value;
        }




        public void DrawGradientBox(float X, float Y, float W, float H, Color topColor, Color bottomColor)
        {
            var vList = ImGui.GetForegroundDrawList();

            int slices = 50; // Number of slices for gradient
            float sliceHeight = H / slices;

            for (int i = 0; i < slices; i++)
            {
                float t = (float)i / slices; // Interpolation factor
                Color sliceColor = Color.FromArgb(
                    (int)(topColor.A * (1 - t) + bottomColor.A * t), // Interpolating opacity
                    (int)(topColor.R * (1 - t) + bottomColor.R * t), // Interpolating Red
                    (int)(topColor.G * (1 - t) + bottomColor.G * t), // Interpolating Green
                    (int)(topColor.B * (1 - t) + bottomColor.B * t)  // Interpolating Blue
                );

                uint sliceColorUint = ColorToUint32(sliceColor);

                // Draw each slice
                vList.AddRectFilled(
                    new Vector2(X, Y + i * sliceHeight),
                    new Vector2(X + W, Y + (i + 1) * sliceHeight),
                    sliceColorUint
                );
            }
        }


        public void DrawFilledCircle(float centerY, float radius, int numSegments = 64)
        {
            var vList = ImGui.GetBackgroundDrawList();

            // Set the center of the circle at the middle of the screen horizontally (Core.Width / 2f)

            float centerX = Core.Width / 2f;

            uint colorR = ColorToUint32(Color.FromArgb((int)(1f * 255), 225, 255, 255)); // Red color with full opacity
            uint colorG = ColorToUint32(Color.FromArgb((int)(1f * 255), 255, 255, 255)); // LimeGreen color with full opacity

            // Shadow parameters
            float shadowOffset = 1.08f; // The subtle offset of the shadow from the circle
            uint shadowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0f, 0f, 0f, 1f)); // Semi-transparent black for a soft shadow

            // Draw shadow (a larger circle slightly offset behind the main one)
            vList.AddCircleFilled(new Vector2(centerX, centerY), radius + shadowOffset, shadowColor, numSegments);

            if (Config.AimBot)
            {
                // Draw main circle
                vList.AddCircleFilled(new Vector2(centerX, centerY), radius, colorR, numSegments);
            }
            else
            {
                // Draw main circle
                vList.AddCircleFilled(new Vector2(centerX, centerY), radius, colorG, numSegments);
            }
        }
        public void DrawGlowCorneredBox(Vector2 topLeft, float width, float height, uint color, float thickness, float glowRadius, float feather)
        {
            var vList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Outer glow layers (for edges and corners)
            for (float i = glowRadius; i > 0; i -= feather)
            {
                // Calculate alpha for the outer layers based on the current radius and feathering
                float alpha = colorVec.W * (i / glowRadius) * 0.02f; // Adjust glow strength with 0.02f factor
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Outer glow on the edges, adjusting thickness for each layer
                // Top-left corner lines
                vList.AddLine(topLeft, new Vector2(topLeft.X + width / 3, topLeft.Y), glowColor, thickness + i);
                vList.AddLine(topLeft, new Vector2(topLeft.X, topLeft.Y + height / 3), glowColor, thickness + i);

                // Top-right corner lines
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width - width / 3, topLeft.Y), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width, topLeft.Y + height / 3), glowColor, thickness + i);

                // Bottom-left corner lines
                vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X + width / 3, topLeft.Y + height), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X, topLeft.Y + height - height / 3), glowColor, thickness + i);

                // Bottom-right corner lines
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width - width / 3, topLeft.Y + height), glowColor, thickness + i);
                vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width, topLeft.Y + height - height / 3), glowColor, thickness + i);

                // Outer glow on the corners (glowing corner dots)
                // Top-left corner glow
                vList.AddCircleFilled(topLeft, i, glowColor);
                // Top-right corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y), i, glowColor);
                // Bottom-left corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X, topLeft.Y + height), i, glowColor);
                // Bottom-right corner glow
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y + height), i, glowColor);
            }

            // Main box lines (center)
            vList.AddLine(topLeft, new Vector2(topLeft.X + width / 3, topLeft.Y), color, thickness);
            vList.AddLine(topLeft, new Vector2(topLeft.X, topLeft.Y + height / 3), color, thickness);

            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width - width / 3, topLeft.Y), color, thickness);
            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width, topLeft.Y + height / 3), color, thickness);

            vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X + width / 3, topLeft.Y + height), color, thickness);
            vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X, topLeft.Y + height - height / 3), color, thickness);

            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width - width / 3, topLeft.Y + height), color, thickness);
            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y + height), new Vector2(topLeft.X + width, topLeft.Y + height - height / 3), color, thickness);
        }

        public void DrawCorneredBox(float X, float Y, float W, float H, uint color, float thickness)
        {
            var vList = ImGui.GetForegroundDrawList();

            float lineW = W / 3;
            float lineH = H / 3;

            vList.AddLine(new Vector2(X, Y - thickness / 2), new Vector2(X, Y + lineH), color, thickness);
            vList.AddLine(new Vector2(X - thickness / 2, Y), new Vector2(X + lineW, Y), color, thickness);
            vList.AddLine(new Vector2(X + W - lineW, Y), new Vector2(X + W + thickness / 2, Y), color, thickness);
            vList.AddLine(new Vector2(X + W, Y - thickness / 2), new Vector2(X + W, Y + lineH), color, thickness);
            vList.AddLine(new Vector2(X, Y + H - lineH), new Vector2(X, Y + H + thickness / 2), color, thickness);
            vList.AddLine(new Vector2(X - thickness / 2, Y + H), new Vector2(X + lineW, Y + H), color, thickness);
            vList.AddLine(new Vector2(X + W - lineW, Y + H), new Vector2(X + W + thickness / 2, Y + H), color, thickness);
            vList.AddLine(new Vector2(X + W, Y + H - lineH), new Vector2(X + W, Y + H + thickness / 2), color, thickness);
        }


        public void DrawGlowFullBox(Vector2 topLeft, float width, float height, uint color, float thickness, float glowRadius, float feather)
        {
            var vList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Adjusted glow radius and feather for more visible, concentrated glow
            float adjustedGlowRadius = glowRadius; // Consider reducing to 10f or lower for tighter glow
            float adjustedFeather = feather; // Reduce to 1f or 0.5f for less spread-out glow

            // Outer glow layers - start glow closer to the box by adjusting initial radius value
            for (float i = adjustedGlowRadius; i > 0; i -= adjustedFeather)
            {
                // Adjust alpha for more visible glow, and reduce glow spread
                float alpha = colorVec.W * (i / adjustedGlowRadius) * 0.1f; // Increased alpha for more visible glow
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Reduce the distance of the first glow layer
                if (i > adjustedGlowRadius * 0.5f) continue; // Skip first glow layers that are too far out

                // Draw glowing rectangles around the box
                vList.AddRect(
                    new Vector2(topLeft.X - i, topLeft.Y - i),
                    new Vector2(topLeft.X + width + i, topLeft.Y + height + i),
                    glowColor,
                    0f, // No rounding
                    ImDrawFlags.None,
                    thickness + i
                );
            }
        }

        public void Draw3dBox(float X, float Y, float W, float H, uint color, float thickness, float glowRadius, float feather, float glowOpacityMultiplier)
        {
            var vList = ImGui.GetForegroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            Vector3[] screentions = new Vector3[]
            {
        new Vector3(X, Y, 0),
        new Vector3(X, Y + H, 0),
        new Vector3(X + W, Y + H, 0),
        new Vector3(X + W, Y, 0),
        new Vector3(X, Y, -W),
        new Vector3(X, Y + H, -W),
        new Vector3(X + W, Y + H, -W),
        new Vector3(X + W, Y, -W)
            };

            // Adjusted glow settings for more concentrated glow and reduced spread
            float adjustedGlowRadius = glowRadius; // Reduce to 10f or smaller
            float adjustedFeather = feather; // Reduce feather to 1f or 0.5f for less spread-out glow
            float adjustedOpacityMultiplier = glowOpacityMultiplier * 2f; // Increase opacity multiplier for stronger glow

            // Apply glow effect with the new settings
            for (float i = adjustedGlowRadius; i > 0; i -= adjustedFeather)
            {
                float alpha = colorVec.W * (i / adjustedGlowRadius) * adjustedOpacityMultiplier;
                alpha = Clamp(alpha, 0, 1);
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                float currentThickness = thickness + (adjustedGlowRadius - i);

                // Front face with circle glow at start and end
                DrawBoxLinesWithGlow(vList, screentions, glowColor, currentThickness, new int[] { 0, 1, 2, 3 });
                AddGlowCircles(vList, screentions[0], currentThickness, glowColor);
                AddGlowCircles(vList, screentions[3], currentThickness, glowColor);

                // Back face with circle glow at start and end
                DrawBoxLinesWithGlow(vList, screentions, glowColor, currentThickness, new int[] { 4, 5, 6, 7 });
                AddGlowCircles(vList, screentions[4], currentThickness, glowColor);
                AddGlowCircles(vList, screentions[7], currentThickness, glowColor);

                // Connecting lines with circle glow at start and end
                for (int j = 0; j < 4; j++)
                {
                    vList.AddLine(new Vector2(screentions[j].X, screentions[j].Y), new Vector2(screentions[j + 4].X, screentions[j + 4].Y), glowColor, currentThickness);
                    AddGlowCircles(vList, screentions[j], currentThickness, glowColor);
                    AddGlowCircles(vList, screentions[j + 4], currentThickness, glowColor);
                }
            }

            // Main box (without glow)
            DrawBoxLinesWithGlow(vList, screentions, color, thickness, new int[] { 0, 1, 2, 3 }); // Front face
            DrawBoxLinesWithGlow(vList, screentions, color, thickness, new int[] { 4, 5, 6, 7 }); // Back face

            for (int j = 0; j < 4; j++)
            {
                vList.AddLine(new Vector2(screentions[j].X, screentions[j].Y), new Vector2(screentions[j + 4].X, screentions[j + 4].Y), color, thickness);
                AddGlowCircles(vList, screentions[j], thickness / 2, color);
                AddGlowCircles(vList, screentions[j + 4], thickness / 2, color);
            }
        }


        void DrawWeaponTextESP(Entity entity, Vector2 headScreenPos, float boxHeight)
        {
            if (!Config.ESPWeapon || entity == null || string.IsNullOrEmpty(entity.WeaponName))
                return;

            Vector2 weaponTextPos = new Vector2(
                headScreenPos.X - ImGui.CalcTextSize(entity.WeaponName).X / 2,
                headScreenPos.Y + boxHeight + 5
            );

            uint textColor = ColorToUint32(Color.White);
            ImGui.GetForegroundDrawList().AddText(weaponTextPos, textColor, entity.WeaponName);
        }


        public void DrawGlowCircleInBox(Vector2 topLeft, float width, float height, uint color, float thickness, float glowRadius, float feather)
        {
            var vList = ImGui.GetBackgroundDrawList();
            Vector4 colorVec = ImGui.ColorConvertU32ToFloat4(color);

            // Add circle glow at each corner of the box
            for (float i = glowRadius; i > 0; i -= feather)
            {
                float alpha = colorVec.W * (i / glowRadius) * 0.1f; // Adjust alpha for visibility
                uint glowColor = ImGui.ColorConvertFloat4ToU32(new Vector4(colorVec.X, colorVec.Y, colorVec.Z, alpha));

                // Draw circle at the four corners
                vList.AddCircleFilled(new Vector2(topLeft.X, topLeft.Y), i, glowColor); // Top-left corner
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y), i, glowColor); // Top-right corner
                vList.AddCircleFilled(new Vector2(topLeft.X, topLeft.Y + height), i, glowColor); // Bottom-left corner
                vList.AddCircleFilled(new Vector2(topLeft.X + width, topLeft.Y + height), i, glowColor); // Bottom-right corner
            }

            // Main box lines (center)
            vList.AddLine(topLeft, new Vector2(topLeft.X + width, topLeft.Y), color, thickness); // Top edge
            vList.AddLine(topLeft, new Vector2(topLeft.X, topLeft.Y + height), color, thickness); // Left edge
            vList.AddLine(new Vector2(topLeft.X + width, topLeft.Y), new Vector2(topLeft.X + width, topLeft.Y + height), color, thickness); // Right edge
            vList.AddLine(new Vector2(topLeft.X, topLeft.Y + height), new Vector2(topLeft.X + width, topLeft.Y + height), color, thickness); // Bottom edge
        }

        // Helper method to add glow circles at the start and end of lines
        private void AddGlowCircles(ImDrawListPtr vList, Vector3 position, float radius, uint glowColor)
        {
            vList.AddCircleFilled(new Vector2(position.X, position.Y), radius, glowColor);
        }


        // Helper method to draw lines for a box face with glow
        private void DrawBoxLinesWithGlow(ImDrawListPtr vList, Vector3[] points, uint color, float thickness, int[] indices)
        {
            for (int i = 0; i < indices.Length; i++)
            {
                int start = indices[i];
                int end = indices[(i + 1) % indices.Length];
                vList.AddLine(new Vector2(points[start].X, points[start].Y), new Vector2(points[end].X, points[end].Y), color, thickness);
            }
        }


        private void DrawSkeleton(Entity entity)
        {
            var drawList = ImGui.GetForegroundDrawList();
            uint lineColor = ColorToUint32(Config.ESPSkeletonColor); // Color for the skeleton lines
            uint circleColor = ColorToUint32(Color.Red); // Color for the circle around the head

            // Convert entity positions to screen space
            var headScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Head, Core.Width, Core.Height);
            var leftWristScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightWrist, Core.Width, Core.Height); // Adjust as per actual mapping
            var spineScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Spine, Core.Width, Core.Height);
            var hipScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Hip, Core.Width, Core.Height); // Adjust as per actual mapping
            var rootScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.Root, Core.Width, Core.Height);
            var rightCalfScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightCalf, Core.Width, Core.Height);
            var leftCalfScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftCalf, Core.Width, Core.Height);
            var rightFootScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightFoot, Core.Width, Core.Height);
            var leftFootScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftFoot, Core.Width, Core.Height);
            var rightWristScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightWrist, Core.Width, Core.Height);
            var leftHandScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftHand, Core.Width, Core.Height);
            var leftShoulderScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftSholder, Core.Width, Core.Height);
            var rightShoulderScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightSholder, Core.Width, Core.Height);
            var rightWristJointScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightWristJoint, Core.Width, Core.Height);
            var leftWristJointScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftWristJoint, Core.Width, Core.Height);
            var leftElbowScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.LeftElbow, Core.Width, Core.Height);
            var rightElbowScreenPos = W2S.WorldToScreen(Core.CameraMatrix, entity.RightElbow, Core.Width, Core.Height); // Adjust if needed

            // Draw skeleton lines


            DrawLine(drawList, spineScreenPos, rightShoulderScreenPos, lineColor); // Spine to Right Shoulder
            DrawLine(drawList, spineScreenPos, hipScreenPos, lineColor);// Spine to hip


            DrawLine(drawList, spineScreenPos, leftShoulderScreenPos, lineColor); // Spine to Left Shoulder
            DrawLine(drawList, leftShoulderScreenPos, rightElbowScreenPos, lineColor); // Left Shoulder to Left Elbow
            DrawLine(drawList, leftElbowScreenPos, rightWristJointScreenPos, lineColor); // Left Elbow to Left Wrist Joint
            // Left Wrist Joint to Left Wrist

            DrawLine(drawList, rightShoulderScreenPos, leftElbowScreenPos, lineColor); // Right Shoulder to Left Elbow
                                                                                       //  DrawLine(drawList, rightElbowScreenPos, leftWristJointScreenPos, lineColor); // Right Elbow to Left Wrist Joint
                                                                                       // Right Wrist Joint to Left Wrist

            DrawLine(drawList, hipScreenPos, rightFootScreenPos, lineColor);// Hip to Right Calf
            DrawLine(drawList, hipScreenPos, leftFootScreenPos, lineColor);// Hip to Left Calf


            // Draw a small circle around the head
            float distance = entity.Distance; // Assume entity.Distance is the distance to the player in game units

            // Calculate the circle radius based on distance (e.g., closer = larger, farther = smaller)
            float baseRadius = 50.0f; // Adjust this base value as needed
            float circleRadius = baseRadius / distance;

            // Draw the circle on the head if the head is visible on screen
            if (headScreenPos.X > 0 && headScreenPos.Y > 0)
            {
                drawList.AddCircle(headScreenPos, circleRadius, circleColor, 30); // 30 segments for the circle
            }

            // Add additional code here to draw the rest of the skeleton using the updated bone positions
        }
        private void DrawLine(ImDrawListPtr drawList, Vector2 startPos, Vector2 endPos, uint color)
        {
            if (startPos.X > 0 && startPos.Y > 0 && endPos.X > 0 && endPos.Y > 0)
            {
                drawList.AddLine(startPos, endPos, color, 1.5f); // Adjust thickness as needed
            }
        }

        public void DrawSmoothCircle(float radius, uint color, float thickness, int segments = 64)
        {
            var vList = ImGui.GetForegroundDrawList();
            var io = ImGui.GetIO();
            float centerX = io.DisplaySize.X / 2;
            float centerY = io.DisplaySize.Y / 2;

            vList.AddCircle(new Vector2(centerX, centerY), radius, color, segments, thickness);
        }



        // Helper function for linear interpolation of colors




        private void DrawHealthBar(short health, short maxHealth, float x, float y, float height, float barThickness = 6f)
        {
            var drawList = ImGui.GetForegroundDrawList();
            float healthPercentage = (float)health / maxHealth;
            float barHeight = height * healthPercentage;

            // Calculate the fixed gradient positions
            float topY = y;
            float bottomY = y + height;



            // Position offsets
            float offsetX = -1; // Move right by 50 units
            float offsetY = 0; // Move down by 30 units

            // Draw Gradient Health Bar
            for (float i = 0; i < height; i++)
            {
                float lerpFactor = i / height; // Linear interpolation factor (0.0 to 1.0 across the full bar height)

                // Interpolate between three colors (top: LimeGreen, middle: Yellow, bottom: Red)
                Color color;
                if (lerpFactor < 0.5f)
                {
                    color = LerpColor(Color.LimeGreen, Color.Yellow, lerpFactor * 2);
                }
                else
                {
                    color = LerpColor(Color.Yellow, Color.Red, (lerpFactor - 0.5f) * 2);
                }

                // Only draw the portion of the gradient visible for the current health
                if (i >= (height - barHeight))
                {
                    drawList.AddLine(
                        new Vector2(x + offsetX, topY + offsetY + i),
                        new Vector2(x + barThickness + offsetX, topY + offsetY + i),
                        ColorToUint32(color)
                    );
                }
            }

            // Draw Stroke (outline)
            float strokeThickness = 1.2f; // Adjust stroke thickness as needed
            drawList.AddRect(new Vector2(x - strokeThickness, y - strokeThickness),
                             new Vector2(x + barThickness + strokeThickness, y + height + strokeThickness),
                             ColorToUint32(Color.Black), // Stroke color
                             3f, // Corner rounding radius
                             ImDrawFlags.RoundCornersAll,
                             strokeThickness);
        }



        private void DrawHealthBarK(short health, short maxHealth, float x, float y, float height, float barThickness = 6f)
        {
            var drawList = ImGui.GetForegroundDrawList();
            float healthPercentage = (float)health / maxHealth;
            float barHeight = height * healthPercentage;

            // Calculate the fixed gradient positions
            float topY = y;
            float bottomY = y + height;



            // Position offsets
            float offsetX = -1; // Move right by 50 units
            float offsetY = 0; // Move down by 30 units

            // Draw Gradient Health Bar
            for (float i = 0; i < height; i++)
            {
                float lerpFactor = i / height; // Linear interpolation factor (0.0 to 1.0 across the full bar height)

                // Interpolate between three colors (top: LimeGreen, middle: Yellow, bottom: Red)
                Color color;
                if (lerpFactor < 0.5f)
                {
                    color = LerpColor(Color.Red, Color.Red, lerpFactor * 2);
                }
                else
                {
                    color = LerpColor(Color.Red, Color.Red, (lerpFactor - 0.5f) * 2);
                }

                // Only draw the portion of the gradient visible for the current health
                if (i >= (height - barHeight))
                {
                    drawList.AddLine(
                        new Vector2(x + offsetX, topY + offsetY + i),
                        new Vector2(x + barThickness + offsetX, topY + offsetY + i),
                        ColorToUint32(color)
                    );
                }
            }

            // Draw Stroke (outline)
            float strokeThickness = 1.2f; // Adjust stroke thickness as needed
            drawList.AddRect(new Vector2(x - strokeThickness, y - strokeThickness),
                             new Vector2(x + barThickness + strokeThickness, y + height + strokeThickness),
                             ColorToUint32(Color.Black), // Stroke color
                             3f, // Corner rounding radius
                             ImDrawFlags.RoundCornersAll,
                             strokeThickness);
        }







        private Color LerpColor(Color start, Color end, float amount)
        {
            return Color.FromArgb(
                (int)(start.A + (end.A - start.A) * amount),
                (int)(start.R + (end.R - start.R) * amount),
                (int)(start.G + (end.G - start.G) * amount),
                (int)(start.B + (end.B - start.B) * amount)
            );
        }


        private int selectedTab = 0;

        private void RenderImgui()
        {
            ImGuiStylePtr style = ImGui.GetStyle();

            // Professional UI Styling
            style.WindowBorderSize = 0f;
            style.WindowRounding = 8f;
            style.FrameBorderSize = 1f;
            style.FrameRounding = 6f;
            style.GrabRounding = 4f;
            style.ScrollbarRounding = 6f;
            style.PopupRounding = 6f;
            style.ItemSpacing = new Vector2(10, 8);
            style.WindowPadding = new Vector2(12, 10);
            style.FramePadding = new Vector2(10, 6);

            // Color Theme - Professional Gray with Subtle Accents
            style.Colors[(int)ImGuiCol.WindowBg] = new Vector4(0.11f, 0.12f, 0.14f, 0.9f); // background
            style.Colors[(int)ImGuiCol.TitleBg] = new Vector4(0.16f, 0.18f, 0.22f, 1f);
            style.Colors[(int)ImGuiCol.TitleBgActive] = new Vector4(0.18f, 0.20f, 0.25f, 1f);
            style.Colors[(int)ImGuiCol.Border] = new Vector4(0.20f, 0.22f, 0.26f, 1f);
            style.Colors[(int)ImGuiCol.FrameBg] = new Vector4(0.18f, 0.20f, 0.23f, 1f);
            style.Colors[(int)ImGuiCol.FrameBgHovered] = new Vector4(0.24f, 0.27f, 0.31f, 1f);
            style.Colors[(int)ImGuiCol.FrameBgActive] = new Vector4(0.28f, 0.30f, 0.36f, 1f);
            style.Colors[(int)ImGuiCol.CheckMark] = new Vector4(0.6f, 0.6f, 0.6f, 1f); // Gray for check mark
            style.Colors[(int)ImGuiCol.SliderGrab] = new Vector4(0.6f, 0.6f, 0.6f, 0.8f); // Slider grab gray
            style.Colors[(int)ImGuiCol.SliderGrabActive] = new Vector4(0.7f, 0.7f, 0.7f, 1f); // Slider grab active gray
            style.Colors[(int)ImGuiCol.Text] = new Vector4(0.95f, 0.96f, 0.98f, 1f); // Text color

            // Button Colors (Gray tone instead of blue)
            style.Colors[(int)ImGuiCol.Button] = new Vector4(0.25f, 0.25f, 0.25f, 1f); // Dark gray
            style.Colors[(int)ImGuiCol.ButtonHovered] = new Vector4(0.35f, 0.35f, 0.35f, 1f); // Lighter gray
            style.Colors[(int)ImGuiCol.ButtonActive] = new Vector4(0.30f, 0.30f, 0.30f, 1f); // Active gray

            // Tab Colors (Gray tones)
            style.Colors[(int)ImGuiCol.Tab] = new Vector4(0.20f, 0.22f, 0.25f, 1f); // Dark gray tab
            style.Colors[(int)ImGuiCol.TabHovered] = new Vector4(0.25f, 0.27f, 0.30f, 1f); // Lighter gray on hover
            style.Colors[(int)ImGuiCol.TabActive] = new Vector4(0.22f, 0.24f, 0.28f, 1f); // Active tab with medium gray

            // Dropdown Colors (Gray tones with a subtle accent for hover)
            style.Colors[(int)ImGuiCol.PopupBg] = new Vector4(0.20f, 0.22f, 0.25f, 1f); // Background color for dropdown

            // Dropdown item colors
            style.Colors[(int)ImGuiCol.MenuBarBg] = new Vector4(0.18f, 0.20f, 0.23f, 1f); // Menu bar background

            // Fonts
            ImGui.PushFont(FontManager.BigFont);

            // Main Window
            ImGui.SetNextWindowSize(new Vector2(600, 450), ImGuiCond.Once);
            ImGui.Begin("CLOUD ENGINE", ImGuiWindowFlags.NoResize);

            // Sidebar
            ImGui.BeginChild("##sidebar", new Vector2(140, 0), ImGuiChildFlags.Border);

            string[] tabs = { "Aim", "Visual", "Settings" ,"Test"};

            for (int i = 0; i < tabs.Length; i++)
            {
                bool isActive = (selectedTab == i);

                ImGui.PushStyleColor(ImGuiCol.Button, isActive ? new Vector4(0.22f, 0.24f, 0.28f, 1.0f) : new Vector4(0.14f, 0.14f, 0.14f, 1.0f)); // Normal button - dark gray, lighter when active
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.28f, 0.30f, 0.35f, 1.0f)); // Hovered button - subtle lighter gray
                ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.22f, 0.24f, 0.28f, 1.0f)); // Active button - same as normal for consistency
                ImGui.PushStyleColor(ImGuiCol.Text, isActive ? new Vector4(1f, 1f, 1f, 1f) : new Vector4(0.7f, 0.7f, 0.7f, 1f)); // Text - white when active, light gray when inactive


                ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 6f);
                ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new Vector2(12, 8));
                ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(0, 6));

                if (ImGui.Button(tabs[i], new Vector2(-1, 0)))
                {
                    selectedTab = i;
                }

                ImGui.PopStyleVar(3);
                ImGui.PopStyleColor(4);
            }

            ImGui.EndChild();



            ImGui.SameLine();
            ImGui.BeginChild("Content", new Vector2(0, 0), ImGuiChildFlags.Border); // Rest of the space

            if (selectedTab == 0)
            {
                ImGui.Text("Aim Hacks Panel");
                if (ImGui.Checkbox("Aimlock - Fov - Aggressive", ref Config.aimbot1))
                {
                    if (Config.aimbot1)
                    {
                        Config.AimLock = true;
                    }
                    else
                    {
                        Config.AimLock = false;
                    }
                }

                if (ImGui.Checkbox("Aimlock - Fov - Normal", ref Config.aimbot2))
                {
                    if (Config.aimbot2)
                    {
                        Config.AimBotMode = "Normal";
                        Config.AimBot = true;
                    }
                    else
                    {
                        Config.AimBot = false;
                    }
                }

                //if (ImGui.Checkbox("AimSilent - Fov - Normal", ref Config.aimbot3))
                //{
                //    if (Config.aimbot3)
                //    {
                //        Config.aimsilent360 = true;
                //    }
                //    else
                //    {
                //        Config.aimsilent360 = false;
                //    }
                //}


                //if (ImGui.Checkbox("AimSilent V2 - Fov - Normal", ref Config.aimbot4))
                //{
                //    if (Config.aimbot4)
                //    {
                //        Config.Silent = true;
                //    }
                //    else
                //    {
                //        Config.Silent = false;
                //    }
                //}

               
                ImGui.Checkbox("Up Player", ref Config.UpPlayer);
                

              
                ImGui.Checkbox("Telekill", ref Config.teli);
               

                ImGui.Text("Up player Power:");
              
                ImGui.SliderFloat("##power", ref Config.test, 30, 100, "%.3f");


                  //ImGui.Text("Telikill Range Power:");
                  //ImGui.SliderFloat("##Range", ref Config.TeleportRange, 0, 100, "%.2f");


                //ImGui.Text("Telikill Range Power:");

                //ImGui.SliderFloat("##Range", ref Config.TeleportRange, 10, 100, "%.2f");



                ImGui.Checkbox("Ignore Knocked", ref Config.IgnoreKnocked);
                ImGui.Checkbox("No Recoil", ref Config.NoRecoil);
                ImGui.Checkbox("Fast Reload", ref Config.FastReload);

                if (ImGui.Checkbox("Aimfov Circle", ref Config.fovbtn))
                {
                    if (Config.fovbtn)
                    {
                        Config.Aimfovc = true;
                        Config.AimFov = true;
                    }
                    else
                    {
                        Config.Aimfovc = false;
                        Config.AimFov = false;
                    }
                }

                ImGui.SameLine();
                ImGui.ColorEdit4("Aimfov Color", ref fovColor, ImGuiColorEditFlags.PickerMask | ImGuiColorEditFlags.NoInputs);
                {
                    Config.Aimfovcolor = Color.FromArgb(
                        (int)(fovColor.W * 255),
                        (int)(fovColor.X * 255),
                        (int)(fovColor.Y * 255),
                        (int)(fovColor.Z * 255)
                    );
                }

                ImGui.SliderInt("AimFov Size", ref Config.AimBotFov, 0, 1000);

               

            }

            else if (selectedTab == 1)
            {
                ImGui.Text("Visuals Panel");
                ImGui.Checkbox("ESP Line", ref Config.ESPLine);
                ImGui.SameLine();
                ImGui.ColorEdit4("ESP Line Color", ref lineColor, ImGuiColorEditFlags.PickerMask | ImGuiColorEditFlags.NoInputs);
                {
                    Config.ESPLineColor = Color.FromArgb(
                        (int)(lineColor.W * 255),
                        (int)(lineColor.X * 255),
                        (int)(lineColor.Y * 255),
                        (int)(lineColor.Z * 255)
                    );
                }
               
                ImGui.Checkbox("ESP Line GRADIENT STRAIGHT FADE", ref Config.ESPLinegrf);
                ImGui.Checkbox("ESP Line GRADIENT STRAIGHT", ref Config.ESPLinegr);

              

                if (!Config.EspUp && !Config.espupHasBeenSet)
                {
                    Config.EspUp = true;
                    Config.espupHasBeenSet = true;
                }

                string currentSelection = Config.EspUp ? "Up" : "Bottom";

                if (ImGui.BeginCombo("ESP Line Position", currentSelection))
                {
                    if (ImGui.Selectable("Up", Config.EspUp))
                    {
                        Config.EspUp = true;
                        Config.EspBottom = false;
                    }

                    if (ImGui.Selectable("Bottom", !Config.EspUp))
                    {
                        Config.EspUp = false;
                        Config.EspBottom = true;
                    }

                    ImGui.EndCombo();
                }

                
                if (ImGui.Checkbox("Enable ESP Box", ref Config.espboxst))
                {
                    if (Config.espboxst)
                    {
                        Config.ESPBox2 = (selectedBoxIndex == 0);
                        Config.ESPBox = (selectedBoxIndex == 1);
                    }
                    else
                    {
                        Config.ESPBox2 = false;
                        Config.ESPBox = false;
                    }
                }
                ImGui.SameLine();
                // Color picker when active
                
                    ImGui.ColorEdit4("ESP Box Color", ref boxColor, ImGuiColorEditFlags.PickerMask | ImGuiColorEditFlags.NoInputs);
                    Config.ESPBoxColor = Color.FromArgb(
                        (int)(boxColor.W * 255),
                        (int)(boxColor.X * 255),
                        (int)(boxColor.Y * 255),
                        (int)(boxColor.Z * 255)
                    );
                

                // Dropdown: always selectable
                string[] boxModes = { "Full Box", "Corner Box" };

                if (ImGui.BeginCombo("ESP Box Type", boxModes[selectedBoxIndex]))
                {
                    for (int i = 0; i < boxModes.Length; i++)
                    {
                        bool isSelected = (i == selectedBoxIndex);
                        if (ImGui.Selectable(boxModes[i], isSelected))
                        {
                            selectedBoxIndex = i;

                            // Apply selection if ESP is enabled
                            if (Config.espboxst)
                            {
                                Config.ESPBox2 = (selectedBoxIndex == 0);
                                Config.ESPBox = (selectedBoxIndex == 1);
                            }
                        }
                        if (isSelected)
                            ImGui.SetItemDefaultFocus();
                    }
                    ImGui.EndCombo();
                }

                // Checkbox to enable/disable selected box
                



                ImGui.Checkbox("ESP Name", ref Config.ESPName);
                ImGui.Checkbox("ESP Distance", ref Config.ESPDistance);
                ImGui.Checkbox("ESP FillBox", ref Config.ESPFillBox);
                ImGui.SameLine();
                ImGui.ColorEdit4("ESP Box Fill Color", ref fillboxColor, ImGuiColorEditFlags.PickerMask | ImGuiColorEditFlags.NoInputs);
                {
                    Config.ESPFillBoxColor = Color.FromArgb(
                        (int)(fillboxColor.W * 255),
                        (int)(fillboxColor.X * 255),
                        (int)(fillboxColor.Y * 255),
                        (int)(fillboxColor.Z * 255)
                    );
                }

                ImGui.Checkbox("ESP Health", ref Config.ESPHealth);
                ImGui.Checkbox("ESP Skeleton", ref Config.ESPSkeleton);
                ImGui.SameLine();
                ImGui.ColorEdit4("ESP  Skeleton Color", ref skeletonColor, ImGuiColorEditFlags.PickerMask | ImGuiColorEditFlags.NoInputs);
                {
                    Config.ESPSkeletonColor = Color.FromArgb(
                        (int)(skeletonColor.W * 255),
                        (int)(skeletonColor.X * 255),
                        (int)(skeletonColor.Y * 255),
                        (int)(skeletonColor.Z * 255)
                    );
                }

                ImGui.Checkbox("ESP Map", ref Config.minimap);
                ImGui.Checkbox("ESP Weapon", ref Config.ESPWeapon);
                ImGui.Checkbox("ESP Weapon Icon", ref Config.ESPWeaponIcon);
                if (ImGui.Button("Refresh ESP"))
                {
                    Core.Entities = new();
                    InternalMemory.Cache = new();
                }

                // Track the state of the checkbox (auto refresh toggle)
              

                if (ImGui.Checkbox("Auto Refresh ESP", ref isAutoRefreshChecked))
                {
                    if (isAutoRefreshChecked)
                    {
                        Task.Run(() =>
                        {
                            try
                            {
                                autorefresh_Tick(null, EventArgs.Empty);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("AutoRefresh failed: " + ex.Message);
                            }
                        });

                    }
                    else
                    {
                        // If checkbox is unchecked, deactivate auto refresh
                        isAutoRefreshActive = false;
                    }
                }


                if (ImGui.Button("Update Entities"))
                {
                    // UpdateEntities();
                }
            }
            else if (selectedTab == 2)
            {
                ImGui.Text("Settings Panel");
                ImGui.Checkbox("Stream Mode", ref Config.StreamMode);
                bool close = false;
                ImGui.Checkbox("Close Panel", ref close);
                {
                    if (close)
                    {
                        KillProcess("HD-Adb");
                        Task.Delay(2000);
                        KillProcess("HD-Player");
                        Task.Delay(1000);
                        Environment.Exit(0);
                    }
                }
            }


            else if (selectedTab == 3)
            {
                ImGui.Text("Test Functions");


                if (ImGui.Checkbox("Enable Silent Aim", ref Config.enableAimBot))
                {
                    if (Config.enableAimBot)
                    {
                        // Logic when enabling Silent Aim
                        Config.SilentAim = true;
                    }
                    else
                    {
                        // Logic when disabling Silent Aim
                        Config.SilentAim = false;
                    }
                }

                ImGui.Spacing();

              //  // Mode selection
              //  ImGui.Text("Select Silent Aim Type:");
              ////  ImGui.SetNextItemWidth(windowWidth * 0.7f);
              //  ImGui.PushStyleColor(ImGuiCol.PopupBg, new Vector4(0.10f, 0.12f, 0.14f, 1.0f));
              //  ImGui.Combo("##optMode", ref _comboBox1, _comboItems1, _comboItems1.Length);
              //  ImGui.PopStyleColor();
              //  Config.AimBotType = (AimBotType)_comboBox1;

              //  switch (Config.AimBotType)
              //  {
              //      case AimBotType.Silent:
              //          Config.SilentAim = true;
              //          Config.AimBotRage = false;
              //          break;
              //      case AimBotType.Rage:
              //          Config.SilentAim = false;
              //          Config.AimBotRage = true;
              //          break;
              //  }

              //  ImGui.Spacing();

                // Target selection
                ImGui.Text("Select Silent aim Type:");
           //     ImGui.SetNextItemWidth(windowWidth * 0.7f);
                ImGui.PushStyleColor(ImGuiCol.PopupBg, new Vector4(0.10f, 0.12f, 0.14f, 1.0f));
                if (ImGui.Combo("##targetMode", ref _comboBox2, _comboItems2, _comboItems2.Length))
                {
                    Config.TargetingMode = (TargetingMode)_comboBox2;
                }
                ImGui.PopStyleColor();

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();
            }

            ImGui.EndChild();


            ImGui.PopFont();





            ImGui.End();
        }








        public void KillProcess(string processName)
        {
            var processes = Process.GetProcessesByName(processName);
            foreach (var process in processes)
            {
                process.Kill();
                process.WaitForExit();
            }
        }



        static uint ColorToUint32(Color color)
        {
            return ImGui.ColorConvertFloat4ToU32(new Vector4(
            (float)(color.R / 255.0),
                (float)(color.G / 255.0),
                (float)(color.B / 255.0),
                (float)(color.A / 255.0)));
        }
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);


        const uint WDA_NONE = 0x00000000;
        const uint WDA_MONITOR = 0x00000001;
        const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011;
        void CreateHandle()
        {

            RECT rect;
            GetWindowRect(Core.Handle, out rect);
            int x = rect.Left;
            int y = rect.Top;
            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;
            ImGui.SetWindowSize(new Vector2((float)width, (float)height));
            ImGui.SetWindowPos(new Vector2((float)x, (float)y));
            Size = new Size(width, height);
            Position = new Point(x, y);

            Core.Width = width;
            Core.Height = height;
            // LoadCustomFont();
            if (Config.StreamMode)
            {
                SetWindowDisplayAffinity(hWnd, WDA_EXCLUDEFROMCAPTURE);
            }
            else
            {
                SetWindowDisplayAffinity(hWnd, WDA_NONE);
            }

        }
    }
}