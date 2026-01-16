# Class to hold the number word arrays (using tuples, not lists)
class NumberWords:
    ONES = ("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine")
    TEENS = ("Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen",
             "Sixteen", "Seventeen", "Eighteen", "Nineteen")
    TENS = ("", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety")


# Function to convert number to words
def number_to_words(num):
    # Check for three-digit range
    if num < 100 or num > 999:
        return "Error: Enter a three-digit number (100-999)."
    
    hundred_digit = num // 100
    remainder = num % 100
    ten_digit = remainder // 10
    one_digit = remainder % 10
    
    words = ""  # We'll build string step-by-step
    
    # Hundreds
    if hundred_digit > 0:
        words += NumberWords.ONES[hundred_digit] + " Hundred"
    
    # Handle remainder
    if remainder == 0:
        # Exactly hundred, e.g., 300
        return words
    
    # Add space before remainder words
    words += " "
    
    if remainder >= 10 and remainder <= 19:
        # Teens special case
        words += NumberWords.TEENS[remainder - 10]
    else:
        # Tens place
        if ten_digit > 1:
            words += NumberWords.TENS[ten_digit]
            if one_digit > 0:
                words += " " + NumberWords.ONES[one_digit]
        else:
            # ten_digit == 0 or 1 but handled teens above
            if one_digit > 0:
                words += NumberWords.ONES[one_digit]
    
    return words


# Function to get valid user input
def get_user_input():
    while True:
        try:
            user_input = input("Enter a three-digit number (100-999): ").strip()
            if len(user_input) != 3 or not user_input.isdigit():
                raise ValueError("Input must be a three-digit number.")
            num = int(user_input)
            if num < 100 or num > 999:
                raise ValueError("Number must be between 100 and 999.")
            return num
        except ValueError as e:
            print("Invalid input:", e)


# Function to ask user to continue or exit
def ask_continue():
    while True:
        choice = input("Do you want to convert another number? (Y/N): ").strip().upper()
        if choice == "Y":
            return True
        elif choice == "N":
            return False
        else:
            print("Please enter Y or N.")


# Main function to run the program
def main():
    print("=== Three Digit Number to Words Converter ===")
    while True:
        number = get_user_input()
        print(f"{number} in words is: {number_to_words(number)}")
        if not ask_continue():
            print("Goodbye!")
            break


# Run program
if __name__ == "__main__":
    main()
