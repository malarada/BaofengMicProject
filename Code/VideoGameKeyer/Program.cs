using System.IO.Ports;
using WindowsInput;

namespace VideoGameKeyer
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Replace with your port and baud rate.
			// Make sure the baud rate between this and the .ino match.
			SerialPort port = new SerialPort("COM8", 57600); 
			port.Open();

			InputSimulator sim = new InputSimulator();

			while (true)
			{
				var line = port.ReadLine().Trim();
				Console.WriteLine(line);

				if (line == "KEY")
				{
					sim.Keyboard.KeyDown(WindowsInput.Native.VirtualKeyCode.VK_L);
				}
				else if (line == "DEKEY")
				{
					sim.Keyboard.KeyUp(WindowsInput.Native.VirtualKeyCode.VK_L);
				}
			}
		}
	}
}
