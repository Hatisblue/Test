package com.gridnine.testing.filter;

import com.gridnine.testing.model.Flight;
import com.gridnine.testing.model.Segment;

import java.time.Duration;
import java.util.List;

public class ExcessiveGroundTimeFilter implements FlightFilter {
    private final long maxGroundTimeHours;

    public ExcessiveGroundTimeFilter(long maxGroundTimeHours) {
        if (maxGroundTimeHours < 0) {
            throw new IllegalArgumentException("Max ground time hours cannot be negative");
        }
        this.maxGroundTimeHours = maxGroundTimeHours;
    }

    @Override
    public List<Flight> filter(List<Flight> flights) {
        return flights.stream()
                .filter(this::hasAcceptableGroundTime)
                .toList();
    }

    private boolean hasAcceptableGroundTime(Flight flight) {
        List<Segment> segments = flight.getSegments();

        if (segments.size() < 2) {
            return true;
        }

        for (int i = 0; i < segments.size() - 1; i++) {
            long groundTimeHours = Duration.between(
                    segments.get(i).getArrivalDate(),
                    segments.get(i + 1).getDepartureDate()
            ).toHours();

            if (groundTimeHours > maxGroundTimeHours) {
                return false;
            }
        }

        return true;
    }
}
