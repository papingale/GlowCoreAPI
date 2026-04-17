namespace GlowCoreAPI.Shared.Utilities

{
    public class NullableDateTime
    {
        private static readonly DateTime DEFAULT_DATETIME = new DateTime(1900, 1, 1);
        private readonly DateTime? value;

        public static NullableDateTime of(DateTime? value)
        {
            return new NullableDateTime(value);
        }

        private NullableDateTime(DateTime? value)
        {
            this.value = value;
        }

        public DateTime GetOrDefault()
        {
            return value.GetValueOrDefault(DEFAULT_DATETIME);
        }
    }
}
