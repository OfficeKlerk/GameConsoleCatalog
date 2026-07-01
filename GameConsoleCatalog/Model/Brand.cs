namespace GameConsoleCatalog.Model
{
    // Brand - класс, описывающий производителя игровых консолейй
    public class Brand
    {
        // Name - наименование производителя (уникальное)
        public string Name { get; set; } = string.Empty;

        // WebSiteUrl - ссылка на сайт производителя
        public string? WebSiteUrl { get; set; }

        public Brand() { }

        public bool IsValid()
        {
            if (string.IsNullOrEmpty(Name))
            {
                return false; 
            }
            if (WebSiteUrl != null && WebSiteUrl == string.Empty)
            {
                return false;
            }
            return true;
        }
    }
}
