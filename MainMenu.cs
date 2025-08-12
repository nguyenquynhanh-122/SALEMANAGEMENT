using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASMPART1DTB
{
    internal class FormMain
    {
        public FormMain()
        {
            // Constructor logic here
            // This is where you would initialize the main menu form
            // For example, you might set up event handlers for buttons
            // or load data into the menu.
        }
        public void ShowDialog()
        {
            // Logic to display the main menu dialog
            // This could include showing a form or console output
            Console.WriteLine("Main Menu is now displayed.");
        }
    }
    public static class Global
    {
        public static string CurrentUserRole { get; set; }
    }

}
