SELECT EXISTS(SELECT 1 FROM users WHERE login = @login);

SELECT EXISTS(SELECT 1 FROM users WHERE email = @email);

INSERT INTO users(login, password_hash, full_name, email, role_id)
VALUES (@login, @hash, @full_name, @email, 3)
RETURNING user_id;

SELECT u.user_id, u.full_name, r.name AS role
FROM users u
JOIN roles r ON r.role_id = u.role_id
WHERE u.login = @login AND u.password_hash = @hash;


SELECT t.task_id, t.title, s.name AS status, p.name AS priority, t.due_date
FROM tasks t
JOIN statuses s   ON s.status_id   = t.status_id
JOIN priorities p ON p.priority_id = t.priority_id
WHERE t.author_id = @user_id
ORDER BY t.created_at DESC;

SELECT t.task_id, t.title, s.name AS status, a.full_name AS author, t.due_date
FROM tasks t
JOIN statuses s ON s.status_id = t.status_id
JOIN users a    ON a.user_id   = t.author_id
WHERE t.status_id = 1 OR t.manager_id = @user_id
ORDER BY t.created_at DESC;

SELECT u.user_id, u.login, u.full_name, u.email, r.name AS role
FROM users u
JOIN roles r ON r.role_id = u.role_id
ORDER BY u.user_id;

UPDATE users SET role_id = @role_id WHERE user_id = @id;


SELECT category_id, name FROM categories ORDER BY name;

SELECT priority_id, name FROM priorities ORDER BY priority_id;

SELECT status_id, name FROM statuses ORDER BY status_id;

SELECT role_id, name FROM roles ORDER BY role_id;

SELECT t.*, c.name AS category, p.name AS priority, s.name AS status,
       a.full_name AS author, m.full_name AS manager
FROM tasks t
JOIN categories c ON c.category_id = t.category_id
JOIN priorities p ON p.priority_id = t.priority_id
JOIN statuses s   ON s.status_id   = t.status_id
JOIN users a      ON a.user_id     = t.author_id
LEFT JOIN users m ON m.user_id     = t.manager_id
WHERE t.task_id = @id;

INSERT INTO tasks(title, description, due_date, author_id, category_id, priority_id, status_id)
VALUES (@title, @description, @due_date, @author_id, @category_id, @priority_id, 1)
RETURNING task_id;

UPDATE tasks
SET title = @title, description = @description, due_date = @due_date,
    category_id = @category_id, priority_id = @priority_id
WHERE task_id = @id;

DELETE FROM tasks WHERE task_id = @id;


SELECT t.task_id, t.title, c.name AS category, p.name AS priority,
       s.name AS status, t.due_date, a.full_name AS author
FROM tasks t
JOIN categories c ON c.category_id = t.category_id
JOIN priorities p ON p.priority_id = t.priority_id
JOIN statuses s   ON s.status_id   = t.status_id
JOIN users a      ON a.user_id     = t.author_id
WHERE (CAST(@search AS text) IS NULL
       OR t.title       ILIKE '%' || @search || '%'
       OR t.description ILIKE '%' || @search || '%'
       OR a.full_name   ILIKE '%' || @search || '%')
  AND (CAST(@category_id AS int) IS NULL OR t.category_id = @category_id)
  AND (CAST(@priority_id AS int) IS NULL OR t.priority_id = @priority_id)
  AND (CAST(@status_id   AS int) IS NULL OR t.status_id   = @status_id)
ORDER BY
  CASE WHEN @sort = 'due_date' THEN t.due_date END ASC,
  CASE WHEN @sort = 'priority' THEN t.priority_id END DESC,
  CASE WHEN @sort = 'title'    THEN t.title END ASC,
  t.task_id;


SELECT s.name AS status, count(*) AS tasks_count
FROM tasks t
JOIN statuses s ON s.status_id = t.status_id
GROUP BY s.name
ORDER BY tasks_count DESC;

SELECT c.name AS category, count(*) AS tasks_count
FROM tasks t
JOIN categories c ON c.category_id = t.category_id
GROUP BY c.name
ORDER BY tasks_count DESC;

SELECT t.task_id, t.title, c.name AS category, p.name AS priority, s.name AS status,
       t.due_date, a.full_name AS author, m.full_name AS manager
FROM tasks t
JOIN categories c ON c.category_id = t.category_id
JOIN priorities p ON p.priority_id = t.priority_id
JOIN statuses s   ON s.status_id   = t.status_id
JOIN users a      ON a.user_id     = t.author_id
LEFT JOIN users m ON m.user_id     = t.manager_id
WHERE t.created_at BETWEEN @date_from AND @date_to
ORDER BY t.created_at;


INSERT INTO task_history(user_id, task_id, old_status_id, new_status_id)
VALUES (@user_id, @task_id, NULL, 1);

UPDATE tasks SET manager_id = @manager_id, status_id = 2
WHERE task_id = @id AND status_id = 1;

UPDATE tasks SET status_id = @new_status_id WHERE task_id = @id;

INSERT INTO task_history(user_id, task_id, old_status_id, new_status_id)
VALUES (@user_id, @id, @old_status_id, @new_status_id);

SELECT h.changed_at, u.full_name, os.name AS old_status, ns.name AS new_status
FROM task_history h
JOIN users u ON u.user_id = h.user_id
LEFT JOIN statuses os ON os.status_id = h.old_status_id
JOIN statuses ns ON ns.status_id = h.new_status_id
WHERE h.task_id = @id
ORDER BY h.changed_at;
