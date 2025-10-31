using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainingController : ControllerBase
    {
        ITrainingRepository trainingRepo;
        public TrainingController(ITrainingRepository repository)
        {
            trainingRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Training> trainings = await trainingRepo.GetAllTrainingsAsync();
            return Ok(trainings);
        }
        [HttpGet("{trainingid}")]
        public async Task<ActionResult> Get(int trainingid)
        {
            try
            {
                Training training = await trainingRepo.GetTrainingAsync(trainingid);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> Post(Training training)
        {
            try
            {
                await trainingRepo.NewTrainingAsync(training);
                return Created($"api/training/{training.TrainingId}", training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Trainer")]
        public async Task<ActionResult> PostTrainer(Trainer trainer)
        {
            try
            {
                await trainingRepo.InsertTrainerAsync(trainer);
                return Created();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Technology")]
        public async Task<ActionResult> PostTechnology(Technology technology)
        {
            try
            {
                await trainingRepo.InsertTechnologiesAsync(technology);
                return Created();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{trainingid}")]
        public async Task<ActionResult> Put(int trainingid, Training training)
        {
            try
            {
                await trainingRepo.UpdateTrainingAsync(trainingid, training);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ByTrainer/{trainerId}")]
        public async Task<ActionResult> GetByTrainer(int trainerId)
        {

            try
            {

                List<Training> trainings = await trainingRepo.GetAllTrainingsByTrainerAsync(trainerId);
                return Ok(trainings);

            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }

        }

        [HttpGet("ByTechnology/{techid}")]
        public async Task<ActionResult> TechnologiesinTraining(int techid)
        {

            try
            {

                List<Training> trainings = await trainingRepo.GetAllTechnologiesInTrainingAsync(techid);
                return Ok(trainings);

            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }

        }

        [HttpDelete("{trainingid}")]

        public async Task<ActionResult> Delete(int trainingid)
        {
            try
            {
                await trainingRepo.DeleteTrainingAsync(trainingid);
                return Ok();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
