package fmi.plovdiv.gym.service;
import fmi.plovdiv.gym.dto.TrainingProgramCreateDto;
import fmi.plovdiv.gym.entity.TrainingProgram;
import java.util.List;


public interface TrainingProgramService {
    TrainingProgram create(TrainingProgramCreateDto dto);

    TrainingProgram getById(Long id);

    List<TrainingProgram> getAll();

    List<TrainingProgram> getByType(String type);

    List<TrainingProgram> getByDuration(int duration);

    List<TrainingProgram> getByCapacity(int capacity);

    TrainingProgram update(Long id, TrainingProgramCreateDto dto);

    void delete(Long id);
}
