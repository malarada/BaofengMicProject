bool active = false;

void setup() {
  // put your setup code here, to run once:
  pinMode(7, INPUT);
  Serial.begin(57600);
}

void loop() {
  // put your main code here, to run repeatedly:
  if (active) {
    if (digitalRead(7) == HIGH) {
      active = false;
      Serial.println("DEKEY");
    }
  }
  else {
    if (digitalRead(7) == LOW) {
      active = true;
      Serial.println("KEY");
    }
  }
}
