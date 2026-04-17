namespace GlowCoreAPI.Utils
{
    public static class BoolByteConverter
    {
        private static byte TRUE = 1;
        private static byte FALSE = 0;

        public static bool Convert(byte? value)
        {
            return value.GetValueOrDefault(FALSE) == FALSE ? false : true;
        }

        public static byte Convert(bool value)
        {
            return value ? TRUE : FALSE;
        }
    }
}