import { mkdir, readFile, readdir, writeFile } from "node:fs/promises";
import { join, resolve } from "node:path";
import type { SessionState } from "../models/types.js";
import { projectRoot } from "./safePaths.js";

export class SessionStore {
  private readonly sessionDir: string;

  constructor() {
    this.sessionDir = resolve(projectRoot(), ".simulation-evaluation-mcp", "sessions");
  }

  async getOrCreate(input: {
    sessionId: string;
    simulatorId?: string;
    scenarioId?: string;
    learnerId?: string;
  }): Promise<SessionState> {
    await mkdir(this.sessionDir, { recursive: true });
    const existing = await this.tryRead(input.sessionId);
    if (existing) return existing;

    const session: SessionState = {
      sessionId: input.sessionId,
      simulatorId: input.simulatorId ?? "unity_xr_simulator",
      scenarioId: input.scenarioId ?? "default_scenario",
      learnerId: input.learnerId,
      startedAt: new Date().toISOString(),
      events: [],
      errors: [],
      completedStepIds: [],
      hintsUsed: 0
    };
    await this.write(session);
    return session;
  }

  async read(sessionId: string): Promise<SessionState> {
    const session = await this.tryRead(sessionId);
    if (!session) throw new Error(`Session not found: ${sessionId}`);
    return session;
  }

  async write(session: SessionState): Promise<void> {
    await mkdir(this.sessionDir, { recursive: true });
    await writeFile(this.pathFor(session.sessionId), `${JSON.stringify(session, null, 2)}\n`, "utf8");
  }

  async list(): Promise<SessionState[]> {
    await mkdir(this.sessionDir, { recursive: true });
    const files = (await readdir(this.sessionDir)).filter((file) => file.endsWith(".json"));
    return Promise.all(files.map(async (file) => JSON.parse(await readFile(join(this.sessionDir, file), "utf8")) as SessionState));
  }

  private async tryRead(sessionId: string): Promise<SessionState | null> {
    try {
      return JSON.parse(await readFile(this.pathFor(sessionId), "utf8")) as SessionState;
    } catch {
      return null;
    }
  }

  private pathFor(sessionId: string): string {
    return join(this.sessionDir, `${sessionId}.json`);
  }
}
