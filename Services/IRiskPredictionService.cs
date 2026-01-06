using System.Threading.Tasks;
using Asandului_Oana_Maria_Lab5.Models;
namespace Asandului_Oana_Maria_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
