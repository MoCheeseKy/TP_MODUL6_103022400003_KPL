// SayaMusicTrack.cs
using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL6_103022400003
{
    internal class SayaMusicTrack
    {
        private int id;
        private string playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            Random random = new Random();
            this.id = random.Next(10000, 99999);
            this.playCount = "0";
            this.title = title;
        }

        public void IncreasePlayCount(int count)
        {
            int current = int.Parse(playCount);
            playCount = (current + count).ToString();
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine("ID     : " + id);
            Console.WriteLine("Title  : " + title);
            Console.WriteLine("Plays  : " + playCount);
        }
    }
}