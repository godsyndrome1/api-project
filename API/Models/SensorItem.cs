namespace AquaFlow.API
{
    public class SensorItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); 
        public string Tag { get; set; } = "";    
        public string Type { get; set; } = "";   
        public double Value { get; set; }     
        public int PosX { get; set; }           
        public int PosY { get; set; }      
    }
}