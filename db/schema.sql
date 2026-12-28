CREATE TABLE users(
    users_id        BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username        TEXT NOT NULL,
    email           TEXT NOT NULL UNIQUE,
    password_hash   TEXT NOT NULL,
    registered_at   TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE categories(
    categories_id   BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    parent_id       BIGINT REFERENCES categories(categories_id) ON DELETE SET NULL,
    users_id        BIGINT NOT NULL REFERENCES users(users_id) ON DELETE CASCADE,
    name            TEXT NOT NULL,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT now(),
    
    UNIQUE(users_id, name),
    CHECK (categories_id <> parent_id)
);

CREATE TABLE expenses(
    expenses_id     BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    users_id        BIGINT NOT NULL REFERENCES users(users_id) ON DELETE CASCADE,
    categories_id   BIGINT REFERENCES categories(categories_id) ON DELETE SET NULL,
    amount          numeric(18,2) NOT NULL CHECK (amount > 0),
    description     TEXT,
    secret_note     TEXT,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT now(),
    purchased_at    TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE tags(
       tags_id      BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
       users_id     BIGINT NOT NULL REFERENCES users(users_id)  ON DELETE CASCADE,
       name         TEXT NOT NULL,
      
       UNIQUE(users_id, name) 
);
       
CREATE TABLE expenses_tags(
       expenses_id  BIGINT REFERENCES expenses(expenses_id) ON DELETE CASCADE,
       tags_id      BIGINT REFERENCES tags(tags_id) ON DELETE CASCADE,
       
       PRIMARY KEY (expenses_id, tags_id)
);

CREATE INDEX idx_expenses_users_id_purchased_at
    ON expenses (users_id, purchased_at DESC);

CREATE INDEX idx_expenses_categories_id
    ON expenses (categories_id);

CREATE INDEX idx_expenses_tags_tags_id
    ON expenses_tags (tags_id);

CREATE INDEX idx_categories_parent_id
    ON categories (parent_id);
