using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace sempahore
{
    public enum Status { Driving, WaitingInCar, WaitingForCar, Walking }
    public class Person: INotifyPropertyChanged
    {
        Random rnd = new Random();
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; OnPropertyChanged(); }
        }
        private Status status;
        public Car car; //angenommen alle wollen zum gleichen auto 
        private Thread thread;
        public bool finishedRide = true;

        public Status Status
        {
            get { return status; }
            set { status = value; OnPropertyChanged(); }
        }

        public Person(int id, Car car)
        {
            this.id = id;
            this.car = car;
            Status = Status.Walking;
        }


        public void TakeSeat()
        {
            Status = Status.WaitingForCar;
            car.TryTakeSeat(this);

        }

        public void Walking()
        {
            Status = Status.Walking;
            Thread.Sleep(rnd.Next(1000, 3000));
        }

        public void Run()
        {
            while (true)
            {
                Walking();
                TakeSeat();
            }
   
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
