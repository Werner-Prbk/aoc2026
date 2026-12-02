cmake_minimum_required(VERSION 3.10)
project(day02)

add_executable(day02 main.cpp)

set_target_properties(day02 PROPERTIES
	CXX_STANDARD 20
	CXX_STANDARD_REQUIRED ON
	CXX_EXTENSIONS OFF
)

target_compile_options(day02 PRIVATE -Wall -Wextra)