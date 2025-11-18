package com.gridnine.testing.filter;

import com.gridnine.testing.model.Flight;
import com.gridnine.testing.model.Segment;
import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;

class DepartureBeforeNowFilterTest {

    private final DepartureBeforeNowFilter filter = new DepartureBeforeNowFilter();

    @Test
    void shouldFilterOutFlightsWithPastDeparture() {
        LocalDateTime past = LocalDateTime.now().minusDays(1);
        LocalDateTime future = LocalDateTime.now().plusDays(1);

        Flight pastFlight = new Flight(List.of(new Segment(past, past.plusHours(2))));
        Flight futureFlight = new Flight(List.of(new Segment(future, future.plusHours(2))));

        List<Flight> result = filter.filter(List.of(pastFlight, futureFlight));

        assertThat(result).containsExactly(futureFlight);
    }

    @Test
    void shouldKeepAllFlightsWithFutureDepartures() {
        LocalDateTime future = LocalDateTime.now().plusDays(1);

        Flight flight1 = new Flight(List.of(new Segment(future, future.plusHours(2))));
        Flight flight2 = new Flight(List.of(new Segment(future.plusHours(3), future.plusHours(5))));

        List<Flight> result = filter.filter(List.of(flight1, flight2));

        assertThat(result).containsExactly(flight1, flight2);
    }

    @Test
    void shouldFilterOutMultiSegmentFlightWithAnyPastDeparture() {
        LocalDateTime past = LocalDateTime.now().minusDays(1);
        LocalDateTime future = LocalDateTime.now().plusDays(1);

        Flight flight = new Flight(List.of(
                new Segment(future, future.plusHours(2)),
                new Segment(past, past.plusHours(1))
        ));

        List<Flight> result = filter.filter(List.of(flight));

        assertThat(result).isEmpty();
    }
}
