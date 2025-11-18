package com.gridnine.testing;

import com.gridnine.testing.data.FlightBuilder;
import com.gridnine.testing.filter.*;
import com.gridnine.testing.model.Flight;

import java.util.List;

public class Main {

    public static void main(String[] args) {
        List<Flight> flights = FlightBuilder.createFlights();

        System.out.println("=== All Flights ===");
        printFlights(flights);

        System.out.println("\n=== Excluding flights departing before now ===");
        FlightFilter departureFilter = new DepartureBeforeNowFilter();
        printFlights(departureFilter.filter(flights));

        System.out.println("\n=== Excluding flights with arrival before departure ===");
        FlightFilter arrivalFilter = new ArrivalBeforeDepartureFilter();
        printFlights(arrivalFilter.filter(flights));

        System.out.println("\n=== Excluding flights with ground time exceeding 2 hours ===");
        FlightFilter groundTimeFilter = new ExcessiveGroundTimeFilter(2);
        printFlights(groundTimeFilter.filter(flights));

        System.out.println("\n=== Applying all filters ===");
        FlightFilter compositeFilter = new CompositeFlightFilter(
                departureFilter,
                arrivalFilter,
                groundTimeFilter
        );
        printFlights(compositeFilter.filter(flights));
    }

    private static void printFlights(List<Flight> flights) {
        if (flights.isEmpty()) {
            System.out.println("No matching flights");
        } else {
            flights.forEach(System.out::println);
        }
    }
}
