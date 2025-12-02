using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SlotMachine
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer spinTimer;
        private int currentCycle = 0;
        private int totalCycles = 0;
        private Random random = new Random();
        private bool isInitialized = false;

        public Form1()
        {
            InitializeComponent();
            
            // Initialize the timer for spin animation
            spinTimer = new System.Windows.Forms.Timer();
            spinTimer.Interval = 50; // Update every 50ms for smooth animation
            spinTimer.Tick += SpinTimer_Tick;

            // Add Form Load event to initialize slots after controls are loaded
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Wait a bit for OpenGL contexts to be ready
            System.Threading.Thread.Sleep(100);
            
            // Initialize slots with random visible textures
            int textureCount = SlotControl.GetTextureCount();
            if (textureCount > 0)
            {
                slot1.SetVisibleTexture(random.Next(textureCount));
                slot2.SetVisibleTexture(random.Next(textureCount));
                slot3.SetVisibleTexture(random.Next(textureCount));
                isInitialized = true;
            }
        }

        private void spinButton_Click(object sender, EventArgs e)
        {
            if (!isInitialized) return;

            // Disable button during spin
            spinButton.Enabled = false;
            cyclesNumeric.Enabled = false;
            resultLabel.Text = "";

            // Start spinning
            totalCycles = (int)cyclesNumeric.Value;
            currentCycle = 0;

            slot1.StartSpinning();
            slot2.StartSpinning();
            slot3.StartSpinning();

            spinTimer.Start();
        }

        private void SpinTimer_Tick(object sender, EventArgs e)
        {
            // Update rotation for all slots
            slot1.UpdateRotation();
            slot2.UpdateRotation();
            slot3.UpdateRotation();

            // Check if we've completed the current cycle (0.5 seconds = 500ms, 10 ticks at 50ms)
            if (spinTimer.Tag == null)
                spinTimer.Tag = 0;

            int tickCount = (int)spinTimer.Tag + 1;
            spinTimer.Tag = tickCount;

            if (tickCount >= 10) // 10 ticks * 50ms = 500ms = 0.5 seconds
            {
                currentCycle++;
                spinTimer.Tag = 0;

                if (currentCycle >= totalCycles)
                {
                    // Stop spinning
                    spinTimer.Stop();
                    slot1.StopSpinning();
                    slot2.StopSpinning();
                    slot3.StopSpinning();

                    // Set final random visible textures
                    int textureCount = SlotControl.GetTextureCount();
                    int result1 = random.Next(textureCount);
                    int result2 = random.Next(textureCount);
                    int result3 = random.Next(textureCount);

                    slot1.SetVisibleTexture(result1);
                    slot2.SetVisibleTexture(result2);
                    slot3.SetVisibleTexture(result3);

                    // Check for win - based on visible front texture, not cube position
                    if (result1 == result2 && result2 == result3)
                    {
                        resultLabel.Text = "🎉 AI CÂȘTIGAT! 🎉";
                        resultLabel.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        resultLabel.Text = "Ai Pierdut. Încearcă Din Nou!";
                        resultLabel.ForeColor = System.Drawing.Color.Red;
                    }

                    // Re-enable controls
                    spinButton.Enabled = true;
                    cyclesNumeric.Enabled = true;
                }
            }
        }
    }
}
