package fmi.plovdiv.gym.repository;

import fmi.plovdiv.gym.entity.GymHall;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;

public interface GymHallRepository extends JpaRepository<GymHall, Long> {

    List<GymHall> findByCity(String city);

    List<GymHall> findByCapacity(int capacity);
}
