namespace SampleRepo.Services;

public class ShippingService
{
    // "30" không có meaning rõ — phải đọc context để biết là kg, lb, hay $ ?
    // "10000" tương tự — VND/kg? Đơn vị?
    public decimal CalculateFee(decimal weight)
    {
        if (weight > 30) return -1;
        return weight * 10000;
    }
}
