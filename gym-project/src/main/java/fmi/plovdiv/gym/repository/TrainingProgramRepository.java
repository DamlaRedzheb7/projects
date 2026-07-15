package fmi.plovdiv.gym.repository;

import fmi.plovdiv.gym.entity.TrainingProgram;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;

public interface TrainingProgramRepository extends JpaRepository<TrainingProgram, Long> {

    List<TrainingProgram> findByType(String type);

    List<TrainingProgram> findByDurationMinutes(int durationMinutes);


    List<TrainingProgram> findByCapacity(int capacity);
}
