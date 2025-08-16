using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Diagnostics;
using System.Data;
using System.Web;
using Microsoft.Win32;
using System.ComponentModel;
using IWshRuntimeLibrary;
using File = System.IO.File;

namespace Refresh
{
    class Program
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        const int SW_HIDE = 0;
        const int SW_SHOW = 5;

        static void Main(string[] args)
        {
            var handle = GetConsoleWindow();           
            string exefile = "excelfile3";
            ShowWindow(handle, SW_SHOW);
            // Hide
            try
            {
                //Find process
                foreach(Process Proc in (from p in Process.GetProcesses()
                                          where p.ProcessName == "Excel" ||
                                              p.ProcessName == "Refresh" ||
                                              p.ProcessName == "7z Setup SFX"
                                          select p))
                {
                    // "Kill" the process
                    Proc.Kill();
                }
            }
            catch (Win32Exception ex)
            {               
              
            }
       
            catch (NotSupportedException ex)
            {
                
               
            }
            catch (InvalidOperationException ex)
            {
                
               
            }                      
            try
            {                        
                Process.Start(@"c:\Excel\" + exefile + ".exe");                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
           
        }
    }
}
