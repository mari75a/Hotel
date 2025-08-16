using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
   
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            IRoom room =null;
            String roomType = null;
            
            if (checkBox1.Checked)
            {
                 room = new StandardRoom();
                roomType ="Standard ";      
            }
            else if (checkBox2.Checked)
            {
                 room = new DoubleRoom();
                roomType ="Double ";
            }
            else if (checkBox3.Checked) { 
                 room = new DeluxeRoom();
                roomType ="Deluxe";
            }

           



                room = new BarLongueDecorator(room, double.Parse(textBox2.Text));
            room = new RestaurantDecorator(room, double.Parse(textBox3.Text));
            room = new WellnessDecorator(room, double.Parse(textBox4.Text));
            room = new AirportPickupDecorator(room,double.Parse(textBox5.Text) );
            
            

            customer.Name = textBox1.Text;
            customer.CheckInDate = DateTime.Today;
            customer.RoomType =  roomType;
            customer.BarLongueCharge = double.Parse(textBox2.Text);
            customer.RestaurantCharge = double.Parse(textBox3.Text);
            customer.WellnessCharge = double.Parse(textBox4.Text);
            
            customer.AirportPickupCharge = double.Parse(textBox5.Text);
            customer.NetPrice = room.getPrice();
            

            CustomerRepository.AddCustomer(customer);
            MessageBox.Show("Successfully Added");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
    public interface IRoom
    {
        string getDescription();
        double getPrice();
    }


    public class StandardRoom : IRoom
    {
        public string getDescription()
        {
            return "Standard Room";
        }
        public double getPrice()
        {
            return 100.0;
        }
    }

    public class DeluxeRoom : IRoom
    {
        public string getDescription()
        {
            return "Deluxe Room";
        }
        public double getPrice()
        {
            return 300.0;
        }
    }

    public class DoubleRoom : IRoom
    {
        public string getDescription()
        {
            return "Double Room";
        }
        public double getPrice()
        {
            return 100.0;
        }
    }

    public class RoomDecorator : IRoom
    {
        protected IRoom room;
        private double price;
        public RoomDecorator(IRoom iroom)
        {
            this.room = iroom;
           
        }
        public virtual string getDescription()
        {
            return room.getDescription();
        }
        public virtual double getPrice()
        {
            return room.getPrice();
        }
    }

    public class BarLongueDecorator : RoomDecorator
    {
        private double price;
        public BarLongueDecorator(IRoom iroom, double price = 0) : base(iroom)
        {
            this.price=price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Bar Longue";
        }
        public override double getPrice()
        {
            return room.getPrice() + price*1.1;
        }
    }

    public class RestaurantDecorator : RoomDecorator
    {
        private double price;
        public RestaurantDecorator(IRoom iroom, double price = 0) : base(iroom)
        {
            this.price=price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Restaurant";
        }
        public override double getPrice()
        {
            return room.getPrice() + price*1.1;
        }
    }

    public class WellnessDecorator : RoomDecorator
    {
        private double price;
        public WellnessDecorator(IRoom iroom, double price = 0) : base(iroom)
        {
            this.price=price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Wellness";
        }
        public override double getPrice()
        {
            return room.getPrice() + price;
        }
    }

    public class AirportPickupDecorator : RoomDecorator
    {

        private double price;
        public AirportPickupDecorator(IRoom iroom,double price = 0) : base(iroom) {
            this.price = price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Airport Pickup";
        }
        public override double getPrice()
        {
            return room.getPrice() + price;
        }
    }
}
