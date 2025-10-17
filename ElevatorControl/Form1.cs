using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace ElevatorControl
{
    public partial class Form1 : Form
    {
        // Variables
        int y_up = 63;
        int y_down = 376;
        int x_door_left_close = 74;
        int x_door_left_open = 12;
        int x_door_right_close = 139;
        int x_door_right_open = 200;

        bool go_up = false;
        bool go_down = false;

        bool arrived_G = false;
        bool arrived_1 = false;

        // Object 
        SpeechSynthesizer reader = new SpeechSynthesizer();

        public Form1()
        {
            InitializeComponent();
        }

        private void going_up()
        {
            if (!arrived_1)
            {
                go_up = true;
                door_close_down();
                UpdateButtonStates();
                insertdata("Lift Going Up");
            }
        }

        private void going_down()
        {
            if (!arrived_G)
            {
                go_down = true;
                door_close_up();
                UpdateButtonStates();
                insertdata("Lift Going Down");
            }
        }

        private void UpdateButtonStates()
        {
            btn_up.Enabled = !arrived_1;
            btn_down.Enabled = !arrived_G;
            btn_1.Enabled = !arrived_1;
            btn_G.Enabled = !arrived_G;
            btn_close.Enabled = true;
            btn_open.Enabled = true;
        }

        private void timer_lift_down_Tick(object sender, EventArgs e)
        {
            if (picture_lift.Top <= y_down)
            {
                picture_lift.Top += 1;
            }
            else
            {
                timer_lift_down.Enabled = false;
                arrived_G = true;
                arrived_1 = false;
                UpdateButtonStates();
                door_open_down();
                UpdateDisplays(global::ElevatorControl.Properties.Resources.G);
            }
        }

        private void timer_lift_up_Tick(object sender, EventArgs e)
        {
            if (picture_lift.Top >= y_up)
            {
                picture_lift.Top -= 1;
            }
            else
            {
                timer_lift_up.Enabled = false;
                arrived_1 = true;
                arrived_G = false;
                UpdateButtonStates();
                door_open_up();
                UpdateDisplays(global::ElevatorControl.Properties.Resources._1);
            }
        }

        private void UpdateDisplays(Image floorImage)
        {
            picture_lift.Image = global::ElevatorControl.Properties.Resources.Inside_of_the_lift;
            display_panel.Image = floorImage;
            display_top.Image = floorImage;
            display_bottom.Image = floorImage;
        }

        private void door_close_down_Tick(object sender, EventArgs e)
        {
            if (door_left_down.Left <= x_door_left_close && door_right_down.Left >= x_door_right_close)
            {
                door_left_down.Left += 1;
                door_right_down.Left -= 1;
            }
            else
            {
                timer_door_close_down.Enabled = false;

                if (go_up)
                {
                    picture_lift.Image = global::ElevatorControl.Properties.Resources.lift_transparent;

                    display_panel.Image = global::ElevatorControl.Properties.Resources.up;
                    display_top.Image = global::ElevatorControl.Properties.Resources.up;
                    display_bottom.Image = global::ElevatorControl.Properties.Resources.up;

                    reader.Speak("Going up");

                    timer_lift_up.Enabled = true;
                    go_up = false;
                }
            }
        }

        private void door_open_down_Tick(object sender, EventArgs e)
        {
            if (door_left_down.Left >= x_door_left_open && door_right_down.Left <= x_door_right_open)
            {
                door_left_down.Left -= 1;
                door_right_down.Left += 1;
            }
            else
            {
                timer_door_open_down.Enabled = false;
            }
        }

        private void timer_door_open_up_Tick(object sender, EventArgs e)
        {
            if (door_left_up.Left >= x_door_left_open && door_right_up.Left <= x_door_right_open)
            {
                door_left_up.Left -= 1;
                door_right_up.Left += 1;
            }
            else
            {
                timer_door_open_up.Enabled = false;
            }
        }

        private void timer_door_close_up_Tick(object sender, EventArgs e)
        {
            if (door_left_up.Left <= x_door_left_close && door_right_up.Left >= x_door_right_close)
            {
                door_left_up.Left += 1;
                door_right_up.Left -= 1;
            }
            else
            {
                timer_door_close_up.Enabled = false;

                if (go_down)
                {
                    picture_lift.Image = global::ElevatorControl.Properties.Resources.lift_transparent;

                    display_panel.Image = global::ElevatorControl.Properties.Resources.down;
                    display_top.Image = global::ElevatorControl.Properties.Resources.down;
                    display_bottom.Image = global::ElevatorControl.Properties.Resources.down;

                    reader.Speak("Going down");

                    timer_lift_down.Enabled = true;
                    go_down = false;
                }
            }
        }

        private void door_close_down()
        {
            reader.Speak("doors closing");
            insertdata("Doors Closing @Ground Floor");
            timer_door_close_down.Enabled = true;
            timer_door_open_down.Enabled = false;
        }

        private void door_close_up()
        {
            reader.Speak("doors closing");
            insertdata("Doors Closing @First Floor");
            timer_door_close_up.Enabled = true;
            timer_door_open_up.Enabled = false;
        }

        private void door_open_down()
        {
            reader.Speak("doors opening");
            insertdata("Doors Opening @Ground Floor");
            timer_door_open_down.Enabled = true;
            timer_door_close_down.Enabled = false;
            btn_G.BackColor = Color.Lime;
        }

        private void door_open_up()
        {
            reader.Speak("doors opening");
            insertdata("Doors Opening @First Floor");
            timer_door_open_up.Enabled = true;
            timer_door_close_up.Enabled = false;
            btn_1.BackColor = Color.Lime;
        }

        private void btn_down_Click(object sender, EventArgs e)
        {
            btn_up.BackColor = Color.Red;
            going_up();
        }

        private void btn_up_Click(object sender, EventArgs e)
        {
            btn_down.BackColor = Color.Red;
            going_down();
        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            if (!arrived_1)
            {
                btn_1.BackColor = Color.Red;
                going_up();
            }
        }

        private void btn_G_Click(object sender, EventArgs e)
        {
            if (!arrived_G)
            {
                btn_G.BackColor = Color.OrangeRed;
                going_down();
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            if (arrived_G)
            {
                door_close_down();
            }
            else if (arrived_1)
            {
                door_close_up();
            }
        }

        private void btn_open_Click(object sender, EventArgs e)
        {
            if (arrived_G)
            {
                door_open_down();
            }
            else if (arrived_1)
            {
                door_open_up();
            }
        }

        private void btn_alarm_Click(object sender, EventArgs e)
        {
            btn_alarm.BackColor = Color.Green;
            reader.Speak("Emergency Stop. Please exit carefully.");
            insertdata("Emergency Stop!");
            timer_lift_down.Enabled = false;
            timer_lift_up.Enabled = false;
            timer_door_open_down.Enabled = true;
            timer_door_open_up.Enabled = true;
            display_panel.Image = global::ElevatorControl.Properties.Resources.alarmbellbutton;
            display_top.Image = global::ElevatorControl.Properties.Resources.alarmbellbutton;
            display_bottom.Image = global::ElevatorControl.Properties.Resources.alarmbellbutton;
        }

        // Database Code
        private DataSet ds = new DataSet();
        private string connectionString = "Server=127.0.0.1;port=3306;Database=elevator_control;Uid=root;Pwd=alluri1693;";

        private void btn_displaylog_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string dbcommand = "SELECT * FROM Actions;";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(dbcommand, conn);
                    conn.Open();
                    adapter.Fill(ds);
                }

                database_listbox.Items.Clear();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    database_listbox.Items.Add($"{row["Date"]}\t\t{row["Time"]}\t\t{row["Action"]}");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Cannot open connection!");
            }
        }

        private void insertdata(string action)
        {
            string dbcommand = "INSERT INTO Actions (Date, Time, Action) VALUES (@date, @time, @action)";
            string date = DateTime.Now.ToString("yyyy-MM-dd"); 
            string time = DateTime.Now.ToString("HH:mm:ss"); 


            database_listbox.Items.Add($"{date}\t\t{time}\t\t{action}");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand command = new MySqlCommand(dbcommand, conn);
                command.Parameters.AddWithValue("@date", date);
                command.Parameters.AddWithValue("@time", time);
                command.Parameters.AddWithValue("@action", action);
                conn.Open();
                command.ExecuteNonQuery();
            }
        }

        // Clear log button click handler
        private void btn_clearlog_Click(object sender, EventArgs e)
        {
            database_listbox.Items.Clear();
        }

        // Exit button click handler
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
