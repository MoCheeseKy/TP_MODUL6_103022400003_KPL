using System;
using System.Collections.Generic;
using System.Diagnostics;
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
            Debug.Assert(title != null, "TITLENYA GABOLEH NULL WOYYY!");
            Debug.Assert(title.Length <= 100, "ALAMAK PANJANGNAY, MAX 100 WOILAH CIK");

            Random random = new Random();
            this.id = random.Next(10000, 99999);
            this.playCount = "0";
            this.title = title;
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count > 0, "PIKIRKAN SECARA LOGIKA, HARUS DIATAS 0 LAH BODOH!");
            Debug.Assert(count <= 10_000_000, "GABOLEH DIATAS 10.000.000, STEP BY STEP DONG!");

            try
            {
                int current = int.Parse(playCount);
                int result = checked(current + count);
                playCount = result.ToString();
            }
            catch (OverflowException)
            {
                Console.WriteLine("ALAMAK, INTEGERNYA PENUH, KECILKAN ATAU INPUT GAGAL LAGI!");
            }
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine("ID     : " + id);
            Console.WriteLine("Title  : " + title);
            Console.WriteLine("Plays  : " + playCount + "\n");
        }
    }
}