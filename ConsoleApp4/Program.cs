using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using System.Speech.Synthesis;
using System.Media;
namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        
        {

            WriteLine(" ▄████████ ▄██   ▄   ▀█████████▄     ▄████████    ▄████████ ▀█████████▄   ▄██████▄      ███     \r\n███    ███ ███   ██▄   ███    ███   ███    ███   ███    ███   ███    ███ ███    ███ ▀█████████▄ \r\n███    █▀  ███▄▄▄███   ███    ███   ███    █▀    ███    ███   ███    ███ ███    ███    ▀███▀▀██ \r\n███        ▀▀▀▀▀▀███  ▄███▄▄▄██▀   ▄███▄▄▄      ▄███▄▄▄▄██▀  ▄███▄▄▄██▀  ███    ███     ███   ▀ \r\n███        ▄██   ███ ▀▀███▀▀▀██▄  ▀▀███▀▀▀     ▀▀███▀▀▀▀▀   ▀▀███▀▀▀██▄  ███    ███     ███     \r\n███    █▄  ███   ███   ███    ██▄   ███    █▄  ▀███████████   ███    ██▄ ███    ███     ███     \r\n███    ███ ███   ███   ███    ███   ███    ███   ███    ███   ███    ███ ███    ███     ███     \r\n████████▀   ▀█████▀  ▄█████████▀    ██████████   ███    ███ ▄█████████▀   ▀██████▀     ▄████▀   \r\n                                                 ███    ███                                     ");
            string message = "Hello welcome to CyberBot. I'll help you with any cyber problems";

            string name;
            WriteLine("what is your name ?");
            name = ReadLine();

            WriteLine("Hi " + name + "\n" + message);

            //creating the voice using written text
            SpeechSynthesizer voice=  new SpeechSynthesizer();
            voice.Speak(message);


            //Lets try another way of having the voice 

            SoundPlayer playter = new SoundPlayer(@"C:\\Users\\Student\\source\\repos\\ConsoleApp4\\ConsoleApp4\\Prog voice over .wav");
            playter.Load();
            playter.Play();

            ReadLine();
        }
    }
}
