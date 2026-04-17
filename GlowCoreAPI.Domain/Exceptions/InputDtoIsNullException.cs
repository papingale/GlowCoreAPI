namespace GlowCoreAPI.Domain.Exceptions
{
    public class InputDtoIsNullException : Exception
    {
        public InputDtoIsNullException()
            : base("A non-null input was expected but null was registered. This may be because of an incorrect structure or format of the input. Recheck the expected structure.")
        {
        }

        public InputDtoIsNullException(string message)
            : base(message)
        {
        }

    }
}
