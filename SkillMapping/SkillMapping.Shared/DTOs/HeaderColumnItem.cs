namespace SkillMapping.Shared.DTOs
{
    public class HeaderColumnItem
    {
        public string? Name { get; set; }
        public string? DisplayName { get; set; }
        public bool IsChecked { get; set; }
        public int? Order { get; set; }
        public HeaderColumnItem Clone()
        {
            return new HeaderColumnItem
            {
                DisplayName = this.DisplayName,
                IsChecked = this.IsChecked,
                Name = this.Name,
                Order = this.Order
            };
        }
    }
}
