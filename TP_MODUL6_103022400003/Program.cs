using TP_MODUL6_103022400003;

SayaMusicTrack track = new SayaMusicTrack("Bohemian Rhapsody");
track.IncreasePlayCount(500);
track.IncreasePlayCount(1000);
track.PrintTrackDetails();

// Precondition TEST
 //SayaMusicTrack trackNull = new SayaMusicTrack(null);
 //SayaMusicTrack trackPanjang = new SayaMusicTrack(new string('A', 101));

// Exception Overflow TEST
SayaMusicTrack track2 = new SayaMusicTrack("Overflow Test Song");

for (int i = 0; i < 300; i++)
{
    track2.IncreasePlayCount(10_000_000);
}

track2.PrintTrackDetails();