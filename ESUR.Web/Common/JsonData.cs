namespace ESUR.Web.Common
{
    public class JsonData
    {
        public enum Result { Ok, Error, Redirect }
        public Result result { get; set; }
        public object content { get; set; }
        public string errorUi { get; set; }
    }
}
