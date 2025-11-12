//Pos Cheat Sheet - Threads

//Man Braucht einen Dispatcher (Zugriff auf den UI-Thread), 
//wenn man im UI etwas von einem Thread aus ändern will

Dispatcher.Invoke(...) ⇒ führt den Code synchron im UI-Thread aus (wartet, bis fertig).
Dispatcher.BeginInvoke(...) ⇒ führt ihn asynchron aus (stellt ihn hinten an, läuft weiter).

//Bsp wie man ihn nutzen kann:

Application.Current.Dispatcher.BeginInvoke(() =>
{
    textInTextBox = "Hallo Sigma";
    BackGroundColor = Brushes.Aqua;
});


// Thread Mechaniken

//Nur ein Thread darf den Codeblock gleichzeitig betreten.
//Alle anderen Threads warten automatisch.
private readonly object locker = new object();
lock (locker)
{
    // Nur ein Thread darf hier gleichzeitig rein
    CriticalSection();
}

Monitor.Wait(locker);

//Gibt das Lock frei.
//Setzt den Thread in den Schlaf (Warteschlange).
//Thread wacht nur auf, wenn Pulse oder PulseAll gerufen wird.
//Muss innerhalb eines lock(locker) stehen.

lock (locker)
{
    while (!condition)  // Warten, bis die Bedingung erfüllt ist
    {
        Monitor.Wait(locker);  // gibt Lock frei & schläft
    }
    // läuft weiter, sobald condition == true
}

Monitor.Pulse(locker);

//Weckt einen wartenden Thread auf.
//Funktioniert nur, wenn du aktuell das gleiche Lock hältst.

lock (locker)
{
    condition = true;
    Monitor.Pulse(locker);  // weckt EINEN Wartenden
}

Monitor.PulseAll(locker);

//Weckt alle wartenden Threads.
//Sie kämpfen dann um das Lock – nur einer kommt zuerst rein.
//Auch hier: Nur im Besitz des gleichen Locks erlaubt.

lock (locker)
{
    condition = true; //eine condition die der andere Thread braucht um anzufangen
    Monitor.PulseAll(locker);  // weckt ALLE Wartenden
}

// ThreadPool (Sredpool) nicht Deadpool!

// Ohne Threadpool:

for (int i = 0; i < 10; i++)
{
    new Thread(() => Console.WriteLine($"Thread {i}")).Start();
}

//mit Threadpool

for (int i = 0; i < 10; i++)
{
    ThreadPool.QueueUserWorkItem(_ =>
    {
        Console.WriteLine($"ThreadPool-Thread {i}");
    });
}

// Semaphoren
//Ein Zähl-Sperrmechanismus, der eine begrenzte Anzahl Threads gleichzeitig in einen kritischen Bereich lässt.
//🔹 Beispiel: 3 Parkplätze, 10 Autos → nur 3 dürfen rein, 7 warten.


//Wichtige Methoden
Wait() oder WaitAsync()	//versucht, Platz zu bekommen (blockiert wenn keiner frei)
Release()				//gibt einen Platz wieder frei
CurrentCount			//zeigt aktuelle freie Plätze

SemaphoreSlim semaphore = new SemaphoreSlim(3); // 3 erlaubte Threads gleichzeitig

public void Worker(int id)
{
    semaphore.Wait(); // Blockiert, falls alle 3 Plätze belegt
    Console.WriteLine($"Thread {id} betritt");
    Thread.Sleep(1000); // Arbeit simulieren
    Console.WriteLine($"Thread {id} verlässt");
    semaphore.Release(); // Platz freigeben
}

for (int i = 0; i < 10; i++)
{
    new Thread(() => Worker(i)).Start();
}


