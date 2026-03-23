namespace HumanDecoder.Data
{
    public class PickerItem<T>
    {
        public T Value { get; set; }
        public string Name { get; set; }

        public PickerItem(T value, string name)
        {
            Value = value;
            Name = name;
        }
    }
}
