namespace PatentRoadmap.Domain;

public class Step
{
    public string Name { get; set; } = string.Empty;
    public DateTime CalculatedDate { get; set; }
    public string Message { get; set; } = string.Empty;

    public void CreateStep(DateTime calculatedDate, DateTime date, string message)
    {
        CalculatedDate = calculatedDate;
        Message = message;
        int days = (calculatedDate.Date - date.Date).Days;
        Name = days switch
        {
            0 => "Внесение авансового платежа",
            30 => "Подача заявления и документов",
            45 => "Получение патента",
            _ => "Шаг дорожной карты"
        };
    }
}
