package fmi.plovdiv.gym.entity;

import jakarta.persistence.*;
import lombok.Data;
import lombok.Getter;
import lombok.Setter;
import lombok.ToString;

import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "TrainingProgram")
@Data
@Getter
@Setter
public class TrainingProgram {
    @Id

    @GeneratedValue(strategy = GenerationType.IDENTITY)
        private Long id;

   @Column(nullable = false)
   private String name;

   @Column(nullable = false)
   private String type;

   @Column(nullable = false)
    private int durationMinutes;

   @Column(nullable = false)
    private int capacity;

   @ManyToMany
   @JoinTable(
           name = "hall_programs",
           joinColumns = @JoinColumn(name = "program_id"),
           inverseJoinColumns = @JoinColumn(name = "hall_id")
   )
   @ToString.Exclude
   private Set<GymHall> halls = new HashSet<>();

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public int getDurationMinutes() {
        return durationMinutes;
    }

    public void setDurationMinutes(int durationMinutes) {
        this.durationMinutes = durationMinutes;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    public Set<GymHall> getHalls() {
        return halls;
    }

    public void setHalls(Set<GymHall> halls) {
        this.halls = halls;
    }
}
