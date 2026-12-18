Feature: Bomba
    A plane flies lower and lower over a city. Drop bombs on the houses
    with Space before you fly into them. (Nagy Gáspár, 1992)

Scenario: The help text
    When I run "BOMBA /?"
    Then the program ends
    And the screen shows "Sok sikert kíván : Nagy Gáspár"

Scenario: The game starts when I press Enter
    When I run "BOMBA"
    Then the screen shows "Nyomj ENTER-t ha kezdhetjük !"
    When I press Enter
    And 1 second passes
    Then the screen shows "pálya"
    And the score is 0
    And I have 3 planes

Scenario: A bomb that hits a house scores a point
    Given the game has started
    When 1 second passes
    And I press Space
    And 2 seconds pass
    Then the score is 1
    And the speaker played 700 Hz

Scenario: Flying into a house costs a plane
    Given the game has started
    When I wait until the game needs a key
    Then the screen shows "Nekimentél !"
    And the screen shows "Még két repülövel próbálkozhatsz !"
    When I press Enter
    And 1 second passes
    Then I have 2 planes

Scenario: When all planes are gone I can put my name on the high-score list
    Given there is no high-score file
    And the game has started
    When I lose all my planes
    Then the screen shows "V É G E !"
    When I press Enter
    And I type "Gaspar" and press Enter
    Then the program ends
    And the high-score list is
        | name     | points |
        | Gaspar   | 0      |
        |          | 0      |

Scenario: The high-score list in CSUCSNEZ
    Given the high-score list is
        | name     | points |
        | Gaspar   | 1992   |
        | Bence    | 300    |
    When I run "CSUCSNEZ"
    Then the screen shows "Gaspar  1992"
    And the screen shows "Bence   300"

Rule: The programs also speak English
    The original Hungarian texts stay; English is a translation for players
    who do not speak Hungarian.

Scenario: The game starts in English
    Given the programs speak English
    When I run "BOMBA"
    Then the screen shows "Press ENTER when you are ready !"
    When I press Enter
    And 1 second passes
    Then the screen shows "level"
    And the screen shows "score"
    And the score is 0
    And I have 3 planes

Scenario: Flying into a house in English
    Given the programs speak English
    And the game has started
    When I wait until the game needs a key
    Then the screen shows "You crashed !"
    And the screen shows "You can still try with two planes !"

Scenario: Game over and the high-score list in English
    Given the programs speak English
    And there is no high-score file
    And the game has started
    When I lose all my planes
    Then the screen shows "G A M E   O V E R !"
    When I press Enter
    Then the screen shows "High scores"

Scenario: The help text in English
    Given the programs speak English
    When I run "BOMBA /?"
    Then the program ends
    And the screen shows "Good luck! Gáspár Nagy"
