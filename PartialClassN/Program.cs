using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartialClassN
{
    /*
     * Partial Class:
     * Partial class is introduced in 2.0 version.
     * Partial class will split a single class into mutiple class files.
     * but class name will be same but class files name should be differs.
     * 
     * when we will go for partial class?
     * whenever multiple resources want to work on a single class 
     * we will go for partial class.
      Step1: open a console application rename it as partial class
      Step2: Add some classs files they are class1.cs
      class2.cs,class3.cs
      Step3:
       partial class multimedia
    {
        internal void VideoRecording()
        {
            Console.WriteLine("Video recording is calling");
        }
    }
    step4:class2.cs files
     partial class multimedia
    {
        internal void AudioRecoding()
        {
            Console.WriteLine("Audio recording is calling");
        }
    }
    step5:class3.cs file
     partial class multimedia
    {
        internal void ImageProcessing()
        {
            Console.WriteLine("Image is processing");
        }
    }
    step6:
    program.cs code

    In asp.net every web page class is a partial class
    ex: webform1,webform2
    In windowsforms every winform class is a partial class
    Ex:Form1,form2,....
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            multimedia obj=new multimedia();
            obj.AudioRecoding();
            obj.VideoRecording();
            obj.ImageProcessing();  
        }
    }
}
