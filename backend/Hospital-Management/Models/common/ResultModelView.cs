namespace Hospital_Management.Models.common
{
    public class ResultModelView<T>
    {
        public bool Success { get; init; }

        public T? Data { get; init; }

        public bool? IsException { get; init; }

        public List<string> Messages { get; init; } = new List<string>();
    }
}
