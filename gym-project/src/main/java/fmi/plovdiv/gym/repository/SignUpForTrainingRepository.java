package fmi.plovdiv.gym.repository;

import fmi.plovdiv.gym.entity.GymHall;
import fmi.plovdiv.gym.entity.SignUpsForTraining;
import fmi.plovdiv.gym.entity.TrainingProgram;
import org.springframework.data.jpa.repository.JpaRepository;

import java.time.LocalDate;
import java.time.LocalTime;
import java.util.List;

public interface SignUpForTrainingRepository extends JpaRepository <SignUpsForTraining, Long> {

    long countByHallAndProgramAndDateAndTime(
            GymHall hall,
            TrainingProgram program,
            LocalDate date,
            LocalTime time
    );

    List<SignUpsForTraining> findByHallAndDateBetween(
            GymHall hall,
            LocalDate from,
            LocalDate to

    );
}
