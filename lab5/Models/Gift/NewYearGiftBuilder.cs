using lab5.Models.Sweets;

namespace lab5.Models.Gift;

public class NewYearGiftBuilder
{
    private NewYearGift _gift = new();

    public NewYearGiftBuilder SetTitle(string title)
    {
        _gift.Title = title;
        return this;
    }

    public NewYearGiftBuilder AddSweet(Sweet sweet)
    {
        _gift.Add(sweet);
        return this;
    }

    public NewYearGiftBuilder AddChocolates(string name, double weight, double sugar, string type, double cocoa, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            _gift.Add(new ChocolateCandy(name, weight, sugar, type, cocoa));
        }
        return this;
    }

    public NewYearGiftBuilder AddLollipops(string name, double weight, double sugar, string flavor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            _gift.Add(new Lollipop(name, weight, sugar, flavor));
        }
        return this;
    }

    public NewYearGift Build()
    {
        var result = _gift;
        _gift = new NewYearGift(); // сброс строителя для возможности повторного использования
        return result;
    }
}