package com.gridnine.testing.filter;

import com.gridnine.testing.model.Flight;
import com.gridnine.testing.model.Segment;
import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;

class CompositeFlightFilterTest {

    @Test
    void shouldApplyAllFiltersInSequence() {
        LocalDateTime past = LocalDateTime.now().minusDays(1);
        LocalDateTime future = LocalDateTime.now().plusDays(1);

        Flight validFlight = new Flight(List.of(
                new Segment(future, future.plusHours(2)),
                new Segment(future.plusHours(3), future.plusHours(5))
        ));

        Flight pastDepartureFlight = new Flight(List.of(new Segment(past, past.plusHours(2))));

        Flight invalidArrivalFlight = new Flight(List.of(new Segment(future, future.minusHours(2))));

        Flight excessiveGroundTimeFlight = new Flight(List.of(
                new Segment(future, future.plusHours(2)),
                new Segment(future.plusHours(5), future.plusHours(7))
        ));

        CompositeFlightFilter compositeFilter = new CompositeFlightFilter(
                new DepartureBeforeNowFilter(),
                new ArrivalBeforeDepartureFilter(),
                new ExcessiveGroundTimeFilter(2)
        );

        List<Flight> result = compositeFilter.filter(List.of(
                validFlight, pastDepartureFlight, invalidArrivalFlight, excessiveGroundTimeFlight
        ));

        assertThat(result).containsExactly(validFlight);
    }

    @Test
    void shouldReturnAllFlightsWhenNoFiltersProvided() {
        LocalDateTime now = LocalDateTime.now();
        Flight flight = new Flight(List.of(new Segment(now, now.plusHours(2))));

        CompositeFlightFilter compositeFilter = new CompositeFlightFilter();

        List<Flight> result = compositeFilter.filter(List.of(flight));

        assertThat(result).containsExactly(flight);
    }
}
