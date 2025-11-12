using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace sempahore
{
    public enum CarStatus { Driving, Waiting}
    public class Car: INotifyPropertyChanged
    {
        public ObservableCollection<Person> seatedList { get; } = new ObservableCollection<Person>();
        private CarStatus carStatus = CarStatus.Waiting;
        public CarStatus CarStatus
        {
            get { return carStatus; }
            set { carStatus = value; OnPropertyChanged(); }
        }

        private int sitze;
        private SemaphoreSlim semaphore;
        private readonly object locker = new object();
        private readonly Barrier barrier;

        public Car(int sitze)
        {
            this.sitze = sitze;
            semaphore = new SemaphoreSlim(sitze, sitze);

            barrier = new Barrier(sitze, _ =>
            {
                // --- Dieser Block wird GENAU EINMAL ausgeführt,
                // wenn 4 Threads barrier.SignalAndWait() erreicht haben. ---

                CarStatus = CarStatus.Driving; // Status sichtbar im UI
                foreach (var p in seatedList)
                    p.Status = Status.Driving; // Alle sitzen & fahren

                Thread.Sleep(3000); // Fahrt simulieren (2 Sekunden)

                // Nach der Fahrt:
                foreach (var p in seatedList)
                    p.Status = Status.Walking; // Alle steigen aus

                // Collection am UI-Thread leeren (für WPF-Binding)
                Application.Current.Dispatcher.Invoke(() => seatedList.Clear());
                //seatedList.Clear();

                // Sitze & Semaphore zurücksetzen
                CarStatus = CarStatus.Waiting;
                Thread.Sleep(1000);
                semaphore.Release(sitze); // GENAU EINMAL je Runde 4 Plätze freigeben
                // wieder bereit für neue Passagiere
            });

        }

        public void TryTakeSeat(Person p)
        {
            semaphore.Wait();
            lock (locker)
            {
                p.Status = Status.WaitingInCar;
                Application.Current.Dispatcher.Invoke(() => seatedList.Add(p));
                //seatedList.Add(p);
                p.Status = Status.WaitingInCar;
            }

            barrier.SignalAndWait();
        }

        public void Drive()
        {
            CarStatus = CarStatus.Driving;
            Thread.Sleep(3000);
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
