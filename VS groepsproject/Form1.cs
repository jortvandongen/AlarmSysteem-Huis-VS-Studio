using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Alarm
{
    public partial class SmartAlarmSystem : Form
    {
        List<Sensor> sensors = new List<Sensor>();
        private readonly BindingSource sensorsBinding = new BindingSource();
       
        bool isArmed = false;
        bool isHome = true;
        bool alertActive = false;

        public SmartAlarmSystem()
        {
            InitializeComponent();
            sensors.Add(new Sensor("Door", "Disarmed")); 
            sensors.Add(new Sensor("LivingRoom West", "Disarmed"));
            sensors.Add(new Sensor("LivingRoom South", "Disarmed"));
            sensors.Add(new Sensor("BedRoom NorthWest", "Disarmed"));
            sensors.Add(new Sensor("BedRoom NorthEast", "Disarmed"));
            sensors.Add(new Sensor("Toilet", "Disarmed"));
            sensors.Add(new Sensor("Kitchen", "Disarmed"));
            sensors.Add(new Sensor("CoatRack", "Disarmed"));
            sensors.Add(new Sensor("Motion", "Disarmed"));

            // Show all sensor icons with the OK image
            sensorDoorIcon.Visible = true;
            sensorWindowLivingRoom1Icon.Visible = true;
            sensorWindowLivingRoom2Icon.Visible = true;
            sensorWindowBedroom1Icon.Visible = true;
            sensorWindowBedroom2Icon.Visible = true;
            sensorWindowCoatrackIcon.Visible = true;
            sensorWindowToiletIcon.Visible = true;
            sensorWindowKitchenIcon.Visible = true;
            sensorMotionIcon.Visible = true;

            // Optional: make the image fit nicely
            sensorDoorIcon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorWindowLivingRoom1Icon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorWindowLivingRoom2Icon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorWindowBedroom1Icon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorWindowBedroom2Icon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorWindowCoatrackIcon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorWindowToiletIcon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorWindowKitchenIcon.SizeMode = PictureBoxSizeMode.Zoom;
            sensorMotionIcon.SizeMode = PictureBoxSizeMode.Zoom;

            // Assign image from resources
            sensorDoorIcon.Image = Properties.Resources.casa;
            sensorWindowLivingRoom1Icon.Image = Properties.Resources.casa;
            sensorWindowLivingRoom2Icon.Image = Properties.Resources.casa;
            sensorWindowBedroom1Icon.Image = Properties.Resources.casa;
            sensorWindowBedroom2Icon.Image = Properties.Resources.casa;
            sensorWindowCoatrackIcon.Image = Properties.Resources.casa;
            sensorWindowToiletIcon.Image = Properties.Resources.casa;
            sensorWindowKitchenIcon.Image = Properties.Resources.casa;
            sensorMotionIcon.Image = Properties.Resources.casa;

            sensorGrid.DataSource = sensors; // keep existing line
            // Bind via BindingSource so we can refresh the grid after updates
            sensorsBinding.DataSource = sensors;
            sensorGrid.DataSource = sensorsBinding;

            // Hide the left row header column and the "new row" placeholder
            sensorGrid.RowHeadersVisible = false;
            sensorGrid.AllowUserToAddRows = false;

            UpdateUI();
        }

        private void UpdateUI() 
        { 
            labelSystemState.Text = isArmed ? "System: Armed" : "System: Disarmed"; 
 
        }

        private void dd_Load(object sender, EventArgs e)
        {

        }

        private void sensorGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnArm_Click(object sender, EventArgs e)
        {
            isArmed = true;
            isHome = false;

            foreach (var s in sensors)
                s.Status = "Armed";
            sensorsBinding.ResetBindings(false);

            sensorDoorIcon.Image = Properties.Resources.OkeyIcon;
            sensorWindowLivingRoom1Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowLivingRoom2Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowBedroom1Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowBedroom2Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowCoatrackIcon.Image = Properties.Resources.OkeyIcon;
            sensorWindowToiletIcon.Image = Properties.Resources.OkeyIcon;
            sensorWindowKitchenIcon.Image = Properties.Resources.OkeyIcon;
            sensorMotionIcon.Image = Properties.Resources.OkeyIcon;

            UpdateUI();
        }

        private void btnDisarm_Click(object sender, EventArgs e)
        {
            isArmed = false;
            isHome = false;
            alertActive = false;

            foreach (var s in sensors)
                s.Status = "Disarmed";
            sensorsBinding.ResetBindings(false);

            sensorDoorIcon.Image = Properties.Resources.casa;
            sensorWindowLivingRoom1Icon.Image = Properties.Resources.casa;
            sensorWindowLivingRoom2Icon.Image = Properties.Resources.casa;
            sensorWindowBedroom1Icon.Image = Properties.Resources.casa;
            sensorWindowBedroom2Icon.Image = Properties.Resources.casa;
            sensorWindowCoatrackIcon.Image = Properties.Resources.casa;
            sensorWindowToiletIcon.Image = Properties.Resources.casa;
            sensorWindowKitchenIcon.Image = Properties.Resources.casa;
            sensorMotionIcon.Image = Properties.Resources.casa;

            UpdateUI();
        }

        private void btn_AlarmKitchen_Click(object sender, EventArgs e)
        {
            sensorWindowKitchenIcon.Image = Properties.Resources.warning1;
            sensorWindowKitchenIcon.Visible = true;
            sensorWindowKitchenIcon.SizeMode = PictureBoxSizeMode.Zoom;

            var kitchen = sensors.FirstOrDefault(s => s.Name == "Kitchen");
            if (kitchen != null)
            {
                kitchen.Status = "Warning";
                sensorsBinding.ResetBindings(false); // refresh the grid
            }
        }

        private void btn_AlarmDoor_Click(object sender, EventArgs e)
        {
            sensorDoorIcon.Image = Properties.Resources.warning1;
            sensorDoorIcon.Visible = true; 
            sensorDoorIcon.SizeMode = PictureBoxSizeMode.Zoom;

            // Update the grid status for "Door"
            var door = sensors.FirstOrDefault(s => s.Name == "Door");
            if (door != null)
            {
                door.Status = "Warning";
                sensorsBinding.ResetBindings(false); // refresh the grid
            }
        }

        private void btn_AlarmBedRoom_Click(object sender, EventArgs e)
        {
            sensorWindowBedroom2Icon.Image = Properties.Resources.warning1; 
            sensorWindowBedroom2Icon.Visible = true;
            sensorWindowBedroom2Icon.SizeMode = PictureBoxSizeMode.Zoom;

            var bedRoom = sensors.FirstOrDefault(s => s.Name == "BedRoom NorthEast");
            if (bedRoom != null)
            {
                bedRoom.Status = "Warning";
                sensorsBinding.ResetBindings(false); // refresh the grid
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Reapply the current mode (Armed / I am home / Disarmed)
            if (!isArmed)
            {
                foreach (var s in sensors) s.Status = "Disarmed";
                sensorsBinding.ResetBindings(false);

                sensorDoorIcon.Image = Properties.Resources.casa;
                sensorWindowLivingRoom1Icon.Image = Properties.Resources.casa;
                sensorWindowLivingRoom2Icon.Image = Properties.Resources.casa;
                sensorWindowBedroom1Icon.Image = Properties.Resources.casa;
                sensorWindowBedroom2Icon.Image = Properties.Resources.casa;
                sensorWindowCoatrackIcon.Image = Properties.Resources.casa;
                sensorWindowToiletIcon.Image = Properties.Resources.casa;
                sensorWindowKitchenIcon.Image = Properties.Resources.casa;
                sensorMotionIcon.Image = Properties.Resources.casa;
            }
            else if (isHome)
            {
                foreach (var s in sensors)
                    s.Status = string.Equals(s.Name, "Motion", StringComparison.OrdinalIgnoreCase) ? "Disarmed" : "Armed";
                sensorsBinding.ResetBindings(false);

                sensorDoorIcon.Image = Properties.Resources.OkeyIcon;
                sensorWindowLivingRoom1Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowLivingRoom2Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowBedroom1Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowBedroom2Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowCoatrackIcon.Image = Properties.Resources.OkeyIcon;
                sensorWindowToiletIcon.Image = Properties.Resources.OkeyIcon;
                sensorWindowKitchenIcon.Image = Properties.Resources.OkeyIcon;
                sensorMotionIcon.Image = Properties.Resources.casa;
            }
            else
            {
                foreach (var s in sensors) s.Status = "Armed";
                sensorsBinding.ResetBindings(false);

                sensorDoorIcon.Image = Properties.Resources.OkeyIcon;
                sensorWindowLivingRoom1Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowLivingRoom2Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowBedroom1Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowBedroom2Icon.Image = Properties.Resources.OkeyIcon;
                sensorWindowCoatrackIcon.Image = Properties.Resources.OkeyIcon;
                sensorWindowToiletIcon.Image = Properties.Resources.OkeyIcon;
                sensorWindowKitchenIcon.Image = Properties.Resources.OkeyIcon;
                sensorMotionIcon.Image = Properties.Resources.OkeyIcon;
            }

            alertActive = false;
            UpdateUI();
        }

        private void btn_AlarmMotion_Click(object sender, EventArgs e)
        {
            sensorMotionIcon.Image = Properties.Resources.warning1;
            sensorMotionIcon.Visible = true;
            sensorMotionIcon.SizeMode = PictureBoxSizeMode.Zoom;

            var motion = sensors.FirstOrDefault(s => s.Name == "Motion");
            if (motion != null)
            {
                motion.Status = "Warning";
                sensorsBinding.ResetBindings(false); // refresh the grid
            }
        }

        private void btn_IamHome_Click(object sender, EventArgs e)
        {
            isArmed = true;
            isHome = true;

            foreach (var s in sensors)
                s.Status = string.Equals(s.Name, "Motion", StringComparison.OrdinalIgnoreCase) ? "Disarmed" : "Armed";
            sensorsBinding.ResetBindings(false);

            sensorDoorIcon.Image = Properties.Resources.OkeyIcon;
            sensorWindowLivingRoom1Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowLivingRoom2Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowBedroom1Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowBedroom2Icon.Image = Properties.Resources.OkeyIcon;
            sensorWindowCoatrackIcon.Image = Properties.Resources.OkeyIcon;
            sensorWindowToiletIcon.Image = Properties.Resources.OkeyIcon;
            sensorWindowKitchenIcon.Image = Properties.Resources.OkeyIcon;
            sensorMotionIcon.Image = Properties.Resources.casa;

            UpdateUI();
        }
    }
}
