package fmi.plovdiv.gym.service;


import fmi.plovdiv.gym.Exception.HallNotFoundException;
import fmi.plovdiv.gym.Exception.ProgramNotFoundException;
import fmi.plovdiv.gym.Exception.SignUpNotFoundException;
import fmi.plovdiv.gym.entity.GymHall;
import fmi.plovdiv.gym.entity.SignUpsForTraining;
import fmi.plovdiv.gym.entity.TrainingProgram;
import fmi.plovdiv.gym.repository.GymHallRepository;
import fmi.plovdiv.gym.repository.SignUpForTrainingRepository;
import fmi.plovdiv.gym.repository.TrainingProgramRepository;
import org.springframework.stereotype.Service;

import java.time.LocalDate;
import java.time.LocalTime;
import java.util.List;

@Service
public class SignUpForTrainingServiceImpl implements SignUpForTrainingService{

    private final SignUpForTrainingRepository signUpForTrainingRepository;
    private  final GymHallRepository gymHallRepository;
    private final TrainingProgramRepository trainingProgramRepository;

    public SignUpForTrainingServiceImpl(
            SignUpForTrainingRepository signUpForTrainingRepository,
            GymHallRepository gymHallRepository,
            TrainingProgramRepository trainingProgramRepository


    )
    {
        this.signUpForTrainingRepository = signUpForTrainingRepository;
        this.gymHallRepository = gymHallRepository;
        this.trainingProgramRepository = trainingProgramRepository;
    }

    @Override
    public SignUpsForTraining create (Long hallId, Long programId, LocalDate date, LocalTime time, String customerName)
    {
        GymHall hall = gymHallRepository.findById(hallId).orElseThrow(HallNotFoundException::new);


        TrainingProgram program = trainingProgramRepository.findById(programId).orElseThrow(ProgramNotFoundException::new);

        long currentCount =
                signUpForTrainingRepository.countByHallAndProgramAndDateAndTime(
                        hall, program, date, time);


        int effectiveCapacity =
                Math.min(hall.getCapacity(), program.getCapacity());

        if (currentCount >= effectiveCapacity) {
            throw new IllegalStateException("No free places for this training slot");
        }

        SignUpsForTraining signUp = new SignUpsForTraining();
        signUp.setHall(hall);
        signUp.setProgram(program);
        signUp.setDate(date);
        signUp.setTime(time);
        signUp.setCustomerName(customerName);

        return signUpForTrainingRepository.save(signUp);

    }
    @Override
    public void delete(Long id) {
        if (!signUpForTrainingRepository.existsById(id)) {
            throw new RuntimeException("Sign-up not found");
        }
        signUpForTrainingRepository.deleteById(id);
    }


    @Override
    public SignUpsForTraining getById(Long id) {
        return signUpForTrainingRepository.findById(id)
                .orElseThrow(SignUpNotFoundException::new);
    }

    @Override
    public List<SignUpsForTraining> getAll() {
        return signUpForTrainingRepository.findAll();
    }
    @Override
    public SignUpsForTraining update(
            Long id,
            Long hallId,
            Long programId,
            LocalDate date,
            LocalTime time,
            String customerName
    ) {
        SignUpsForTraining signUp = signUpForTrainingRepository.findById(id)
                .orElseThrow(SignUpNotFoundException::new);

        GymHall hall = gymHallRepository.findById(hallId)
                .orElseThrow(HallNotFoundException::new);

        TrainingProgram program = trainingProgramRepository.findById(programId)
                .orElseThrow(ProgramNotFoundException::new);

        long currentCount =
                signUpForTrainingRepository.countByHallAndProgramAndDateAndTime(
                        hall, program, date, time
                );

        int effectiveCapacity =
                Math.min(hall.getCapacity(), program.getCapacity());

        if (currentCount >= effectiveCapacity) {
            throw new IllegalStateException("No free places for this training slot");
        }

        signUp.setHall(hall);
        signUp.setProgram(program);
        signUp.setDate(date);
        signUp.setTime(time);
        signUp.setCustomerName(customerName);

        return signUpForTrainingRepository.save(signUp);
    }



}
