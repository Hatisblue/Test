package com.gridnine.testing.filter;

import com.gridnine.testing.model.Flight;

import java.util.Arrays;
import java.util.List;

public class CompositeFlightFilter implements FlightFilter {
    private final List<FlightFilter> filters;

    public CompositeFlightFilter(FlightFilter... filters) {
        this.filters = Arrays.asList(filters);
    }

    @Override
    public List<Flight> filter(List<Flight> flights) {
        List<Flight> result = flights;
        for (FlightFilter filter : filters) {
            result = filter.filter(result);
        }
        return result;
    }
}
