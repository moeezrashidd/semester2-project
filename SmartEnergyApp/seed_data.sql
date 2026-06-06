/* Seed script for SmartEnergyApp database */
INSERT INTO users (username, password_hash, email) VALUES
    ('alice', 'alice_pass_hash', 'alice@example.com'),
    ('bob',   'bob_pass_hash',   'bob@example.com'),
    ('carol', 'carol_pass_hash', 'carol@example.com');

/* Optional: create a house for each user */
INSERT INTO Houses (name, address, User_idUser) VALUES
    ('Alice House', '123 Main St', (SELECT id FROM users WHERE username = 'alice')),
    ('Bob House',   '456 Oak Ave', (SELECT id FROM users WHERE username = 'bob')),
    ('Carol House', '789 Pine Rd', (SELECT id FROM users WHERE username = 'carol'));
