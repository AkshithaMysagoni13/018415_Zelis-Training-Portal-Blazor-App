using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public interface ITraineeRepository
    {
        Task NewTraineeAsync(Trainee trainee);
        Task<Trainee> GetTraineeAsync(int traineeid, int empid);
        Task<List<Trainee>> GetAllTraineesAsync();
        Task UpdateTraineeAsync(int traineeid, int empid, Trainee trainee);
        Task DeleteTraineeAsync(int traineeid, int empid);
        Task<List<Trainee>> GetTraineesByStatusAsync(string status);
        Task<List<Trainee>> GetAllTrainingsByTraineeAsync(int trainingid);

        Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int empid);

        Task InsertEmployeeAsync(Employee employee);

    }
}
