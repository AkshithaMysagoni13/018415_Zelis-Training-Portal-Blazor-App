using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TraineeController : ControllerBase
    {
        ITraineeRepository traineeRepo;
        public TraineeController(ITraineeRepository repository)
        {
            traineeRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Trainee> trainees = await traineeRepo.GetAllTraineesAsync();
            return Ok(trainees);
        }

        [HttpGet("{trainingid}/{empid}")]
        public async Task<ActionResult> Get(int trainingid, int empid)
        {
            try
            {
                Trainee trainee = await traineeRepo.GetTraineeAsync(trainingid, empid);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> Post(Trainee trainee)
        {
            try
            {
                await traineeRepo.NewTraineeAsync(trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{trainingid}/{empid}")]
        public async Task<ActionResult> Put(int trainingid,int empid, Trainee trainee)
        {
            try
            {
                await traineeRepo.UpdateTraineeAsync(trainingid,empid, trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("ByStatus/{status}")]
        public async Task<ActionResult> GetTraineeByStatus(string status)
        {

            try
            {
                List<Trainee> trainee = await traineeRepo.GetTraineesByStatusAsync(status);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("ByTraining/{trainingId}")]
        public async Task<ActionResult> TrainingByTrainee(int trainingId)
        {
            try
            {
                List<Trainee> trainee = await traineeRepo.GetAllTrainingsByTraineeAsync(trainingId);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByEmployee/{empid}")]
        public async Task<ActionResult> TraineesByEmployee(int empid)
        {
            try
            {
                List<Trainee> trainee = await traineeRepo.GetAllTraineesByEmployeeAsync(empid);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        
        [HttpDelete("{trainingid}/{empid}")]

        public async Task<ActionResult> Delete(int trainingid, int empid)
        {
            try
            {
                await traineeRepo.DeleteTraineeAsync(trainingid, empid);
                return Ok();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Employee")]
        public async Task<IActionResult> Post(Employee employee)
        {
            try
            {
                await traineeRepo.InsertEmployeeAsync(employee);
                return Ok(employee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
 

    }
}
