namespace Univerdade5by5.Models
{
    public class Phone
    {
        public string Number { get; set; }
        public string Type { get; set; }
        
        public Phone(string number, string type)
        {
            if(number != null && type != null)
            {
                Number = number;
                Type = type;
            }else if (number != null)
            {
                Number = number;
            }else if (type != null)
            {
                Type = type;
            }            

        }
    }

}