CREATE TABLE clients (
    id INT NOT NULL PRIMARY KEY IDENTITY,
    name VARCHAR (100) NOT NULL,
    email VARCHAR (150) NOT NULL UNIQUE,
    phone VARCHAR(20) NULL,
    address VARCHAR(100) NULL,
	username VARCHAR(50) NOT NULL UNIQUE,
	password VARCHAR(20) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);


INSERT INTO clients (name, email, phone, address, username, password)
VALUES
('Ivan Kitaiski', 'ivanK123@gmail.com', '+359875451234', 'Plovdiv, Bulgaria', 'Ivan4oK', '1234'),
('Elon Musk', 'elon.musk@spacex.com', '+111222333', 'Florida, USA', 'Elon_Musk', '1234'),
('Sveti Petur', 'Saint.P@gmail.com', '+359891234567', 'Kalofer, Bulgaria', 'SvPetur', '1234'),
('Ivan Rilski', 'rilski@gmail.com', '+359359359359', 'Belchin, Bulgaria', 'Ivanskii', '1234'),
('Kristian Ronaldo', 'cristiano.ronaldo@gmail.com', '+32447788993', 'Manchester, England', 'Krisko', '1234'),
('Boris Blqt', 'boris.blqt@gmail.com', '+4499778855', 'Moscow, Russia', 'Blqt', '1234');