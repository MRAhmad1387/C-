using System;
using System.Collections.Generic;
using System.Text;
using C_;

namespace C_
{
    public class laaptop 
    {
      

        public string model_name { get; set; }
        public int rom { get; set; }
        
        public int year {  get; set; }
        public string color { get; set; }
        


        public void laptop_show()
        {
            Console.WriteLine($"Laptop Name is : {model_name}  year is : {year}  and rom is {rom} and color is {color}");
        }
        
    }
}
